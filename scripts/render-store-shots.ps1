<#
.SYNOPSIS
  Renders the Microsoft Store listing screenshots + hero art (ko/en) for ShotLog.

.DESCRIPTION
  Two stages, so the app never has to know about layout or marketing copy:
    1. The app's --screens dev hook writes the raw *materials* per language — 2x window renders,
       synthetic captured-app art, and the REAL exporter's Markdown/HTML output.
    2. Headless Chrome (or Edge) renders scripts\store-shots\scene.html over those materials at
       1920x1080, adding layout and the localized captions (edit captions in scene.html, COPY).

  Run from the repo root (after a build, or pass -Build):
      powershell -ExecutionPolicy Bypass -File scripts\render-store-shots.ps1 -Build

  Output: docs\store\screenshots\<lang>\0N-<scene>.png  and  docs\store\assets\Hero-1920x1080.<lang>.png
  The scene stylesheet pulls the Pretendard web font from jsDelivr; offline it falls back to Malgun Gothic.
#>
param(
    [switch]$Build,
    [string[]]$Lang = @('ko', 'en')
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$browser = @(
    "$env:ProgramFiles\Google\Chrome\Application\chrome.exe",
    "${env:ProgramFiles(x86)}\Google\Chrome\Application\chrome.exe",
    "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $browser) { throw 'Chrome or Edge is required for headless rendering.' }

if ($Build) { dotnet build ShotLog.sln -nologo -v q; if ($LASTEXITCODE) { throw 'build failed' } }

function To-FileUrl([string]$path) { ([System.Uri](Resolve-Path $path).Path).AbsoluteUri }

# Scene order = listing order. Settings is deliberately absent: it sells nothing.
$scenes = 'capture', 'annotate', 'export', 'inbox', 'local'
$sceneHtml = To-FileUrl 'scripts\store-shots\scene.html'
$icon = To-FileUrl 'docs\store\assets\StoreTile-300x300.png'
$work = Join-Path $env:TEMP 'ShotLog-store-shots'
$profileDir = Join-Path $work 'chrome-profile'

foreach ($l in $Lang) {
    $mat = Join-Path $work $l
    if (Test-Path $mat) { Remove-Item -Recurse -Force $mat }
    New-Item -ItemType Directory -Force $mat | Out-Null

    # Stage 1 — materials from the app itself.
    dotnet run --project src\ShotLog\ShotLog.csproj --no-build -- --screens $mat $l
    $log = Get-Content (Join-Path $env:APPDATA 'ShotLog\screens.log') -Raw
    if ($log -notmatch 'RESULT=OK') { throw "--screens failed for ${l}:`n$log" }

    # The scene page can't fetch() under file://, so hand it the Markdown as a script.
    # (Read via .NET: Get-Content -Raw decorates the string with PS* note properties, and ConvertTo-Json
    #  would then serialize an object instead of a plain string.)
    $md = [System.IO.File]::ReadAllText((Join-Path $mat 'export.md'))
    "window.MAT = { md: $(ConvertTo-Json -InputObject $md) };" | Set-Content (Join-Path $mat 'materials.js') -Encoding UTF8

    # Stage 2 — compose.
    $out = Join-Path $root "docs\store\screenshots\$l"
    New-Item -ItemType Directory -Force $out | Out-Null
    Get-ChildItem $out -Filter '*.png' | Remove-Item -Force
    $matUrl = To-FileUrl $mat

    $jobs = @()
    for ($i = 0; $i -lt $scenes.Count; $i++) { $jobs += ,@($scenes[$i], (Join-Path $out ('{0:D2}-{1}.png' -f ($i + 1), $scenes[$i]))) }
    $jobs += ,@('hero', (Join-Path $root "docs\store\assets\Hero-1920x1080.$l.png"))

    foreach ($j in $jobs) {
        $url = "${sceneHtml}?scene=$($j[0])&lang=$l&mat=$([uri]::EscapeDataString($matUrl))&icon=$([uri]::EscapeDataString($icon))"
        # Chrome reports progress on stderr; under 'Stop', PowerShell 5.1 turns that into a terminating error.
        $ErrorActionPreference = 'Continue'
        & $browser --headless=new --disable-gpu --hide-scrollbars --allow-file-access-from-files `
            "--user-data-dir=$profileDir" --window-size=1920,1080 --virtual-time-budget=8000 `
            "--screenshot=$($j[1])" $url 2>&1 | Out-Null
        $ErrorActionPreference = 'Stop'
        if (-not (Test-Path $j[1])) { throw "render failed: $($j[1])" }
        Write-Host "  $l  $($j[0])  ->  $($j[1].Substring($root.Length + 1))"
    }
}
Write-Host 'Done.'
