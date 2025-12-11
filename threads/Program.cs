using System;

class Program
{
    static void Main()
    {
        var counter = new Counter();

        var loop = new EventLoopBuilder()
            .WithName("CounterLoop")
            .AutoStart()
            .Build();

        loop.Post(() => counter.Increment(5));
        loop.Post(() => counter.Decrement(2));
        loop.Post(() => counter.Increment(10));
        loop.Post(() => counter.Reset());
        loop.Post(() => counter.Increment(7));

        loop.Stop();

        Console.WriteLine($"Counter final value: {counter.Value}");
    }
}

