using System;
using System.Collections.Concurrent;
using System.Threading;

public class EventLoop
{
    private readonly BlockingCollection<Action> _queue;
    private readonly string _threadName;
    private readonly bool _isBackground;
    private readonly bool _autoStart;

    private Thread? _thread;
    private volatile bool _isRunning;

    internal EventLoop(
        BlockingCollection<Action> queue,
        string threadName,
        bool isBackground,
        bool autoStart)
    {
        _queue = queue;
        _threadName = threadName;
        _isBackground = isBackground;
        _autoStart = autoStart;

        if (_autoStart)
            Start();
    }

    public bool IsRunning => _isRunning;
    public int? ThreadId => _thread?.ManagedThreadId;

    public void Start()
    {
        if (_thread != null)
            return;

        _thread = new Thread(Run)
        {
            IsBackground = _isBackground,
            Name = _threadName
        };

        _isRunning = true;
        _thread.Start();
    }

    public void Post(Action action)
    {
        if (action == null)
            throw new ArgumentNullException(nameof(action));

        if (!_isRunning)
            throw new InvalidOperationException("EventLoop is not running.");

        _queue.Add(action);
    }

    public void Stop()
    {
        if (!_isRunning)
            return;

        _isRunning = false;
        _queue.CompleteAdding();

        _thread?.Join();
    }

    private void Run()
    {
        try
        {
            foreach (var action in _queue.GetConsumingEnumerable())
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"EventLoop exception: {ex}");
                }
            }
        }
        finally
        {
            _isRunning = false;
        }
    }
}

