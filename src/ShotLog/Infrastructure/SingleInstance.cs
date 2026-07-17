using System;
using System.Threading;

namespace ShotLog.Infrastructure;

/// <summary>
/// Ensures a single running instance via a named <see cref="Mutex"/>, and lets a
/// second launch wake the first one through a named <see cref="EventWaitHandle"/>. Ported from OrbitDock.
/// </summary>
public sealed class SingleInstance : IDisposable
{
    private readonly Mutex _mutex;
    private readonly EventWaitHandle _signal;
    private readonly bool _owns;
    private readonly Thread? _listener;
    private volatile bool _running = true;

    public bool IsFirstInstance { get; }

    /// <summary>Raised on the first instance when a second instance requests attention.</summary>
    public event EventHandler? SecondInstanceRequested;

    public SingleInstance(string name)
    {
        _mutex = new Mutex(initiallyOwned: true, name + ".mutex", out bool createdNew);
        IsFirstInstance = createdNew;
        _owns = createdNew;
        _signal = new EventWaitHandle(false, EventResetMode.AutoReset, name + ".signal");

        if (IsFirstInstance)
        {
            _listener = new Thread(ListenLoop)
            {
                IsBackground = true,
                Name = "ShotLog.SingleInstanceListener",
            };
            _listener.Start();
        }
    }

    private void ListenLoop()
    {
        while (_running)
        {
            if (_signal.WaitOne(500) && _running)
                SecondInstanceRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SignalFirstInstance() => _signal.Set();

    public void Dispose()
    {
        _running = false;

        // Only the first instance has a listener to wake. A second instance reaching here has
        // already called SignalFirstInstance(); setting the shared, named, auto-reset event a
        // second time on its way out handed the first instance a phantom "show the Inbox".
        if (_owns)
        {
            try { _signal.Set(); } catch { /* waking the listener to exit */ }
        }

        bool listenerStopped = _listener == null || _listener.Join(1000);

        // Disposing the event out from under a listener still parked in WaitOne throws
        // ObjectDisposedException on that background thread — an unhandled crash on the way out.
        // The Join can genuinely time out: the listener's handler blocks on Dispatcher.Invoke, and
        // the UI thread it waits for is the one sitting right here. If it didn't stop, leave the
        // handle be; the process is exiting and the OS reclaims it either way.
        if (listenerStopped) _signal.Dispose();

        if (_owns)
        {
            try { _mutex.ReleaseMutex(); } catch { /* not owned anymore */ }
        }
        _mutex.Dispose();
    }
}
