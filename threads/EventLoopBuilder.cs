using System;
using System.Collections.Concurrent;

public class EventLoopBuilder
{
    private string _threadName = "EventLoop";
    private bool _isBackground = true;
    private bool _autoStart = true;
    private int? _boundedCapacity = null;

    public EventLoopBuilder WithName(string name)
    {
        _threadName = name;
        return this;
    }

    public EventLoopBuilder AsBackground(bool isBackground = true)
    {
        _isBackground = isBackground;
        return this;
    }

    public EventLoopBuilder AutoStart(bool autoStart = true)
    {
        _autoStart = autoStart;
        return this;
    }

    public EventLoopBuilder WithBoundedCapacity(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _boundedCapacity = capacity;
        return this;
    }

    public EventLoop Build()
    {
        BlockingCollection<Action> queue;

        if (_boundedCapacity.HasValue)
        {
            queue = new BlockingCollection<Action>(
                new ConcurrentQueue<Action>(),
                _boundedCapacity.Value);
        }
        else
        {
            queue = new BlockingCollection<Action>();
        }

        return new EventLoop(queue, _threadName, _isBackground, _autoStart);
    }
}

