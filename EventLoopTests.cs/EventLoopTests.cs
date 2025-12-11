using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class EventLoopTests
{
    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_ShouldProcessSingleEvent()
    {
        var counter = new Counter();
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_Single")
            .AutoStart()
            .Build();

        loop.Post(() => counter.Increment(10));
        loop.Stop();

        Assert.AreEqual(10, counter.Value);
    }

    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_ShouldProcessEventsInOrder()
    {
        var counter = new Counter();
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_Order")
            .AutoStart()
            .Build();

        loop.Post(() => counter.Increment(5));
        loop.Post(() => counter.Decrement(2));
        loop.Post(() => counter.Increment(10));
        loop.Post(() => counter.Reset());
        loop.Post(() => counter.Increment(7));

        loop.Stop();

        Assert.AreEqual(7, counter.Value);
    }

    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_ShouldRunAllEventsOnSingleThread()
    {
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_SingleThread")
            .AutoStart()
            .Build();

        int? threadId1 = null;
        int? threadId2 = null;
        int? threadId3 = null;

        loop.Post(() => threadId1 = Thread.CurrentThread.ManagedThreadId);
        loop.Post(() => threadId2 = Thread.CurrentThread.ManagedThreadId);
        loop.Post(() => threadId3 = Thread.CurrentThread.ManagedThreadId);

        loop.Stop();

        Assert.IsNotNull(threadId1);
        Assert.AreEqual(threadId1, threadId2);
        Assert.AreEqual(threadId1, threadId3);
    }

    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_Stop_ShouldBeIdempotent()
    {
        var counter = new Counter();
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_StopIdempotent")
            .AutoStart()
            .Build();

        loop.Post(() => counter.Increment(1));
        loop.Stop();
        loop.Stop();

        Assert.AreEqual(1, counter.Value);
    }

    [TestMethod]
    [Timeout(2000)]
    public void Builder_ShouldCreateLoopNotRunning_WhenAutoStartFalse()
    {
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_ManualStart")
            .AutoStart(false)
            .Build();

        Assert.IsFalse(loop.IsRunning);
        Assert.IsNull(loop.ThreadId);

        loop.Start();

        Assert.IsTrue(loop.IsRunning);
        Assert.IsNotNull(loop.ThreadId);

        loop.Stop();
    }

    [TestMethod]
    [Timeout(2000)]
    public void Post_ShouldThrow_WhenLoopNotRunning()
    {
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_PostNotRunning")
            .AutoStart(false)
            .Build();

        Assert.ThrowsException<InvalidOperationException>(() =>
        {
            loop.Post(() => { });
        });
    }

    [TestMethod]
    [Timeout(3000)]
    public void EventLoop_ShouldHandleMultipleProducers()
    {
        var counter = new Counter();
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_MultiProducer")
            .AutoStart()
            .Build();

        int producers = 5;
        int incrementsPerProducer = 100;
        var tasks = new List<Task>();

        for (int p = 0; p < producers; p++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int i = 0; i < incrementsPerProducer; i++)
                {
                    loop.Post(() => counter.Increment(1));
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());
        loop.Stop();

        int expected = producers * incrementsPerProducer;
        Assert.AreEqual(expected, counter.Value);
    }

    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_ShouldStopGracefully_AfterNoEvents()
    {
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_StopNoEvents")
            .AutoStart()
            .Build();

        loop.Stop();

        Assert.IsFalse(loop.IsRunning);
    }

    [TestMethod]
    [Timeout(2000)]
    public void EventLoop_ShouldProcessEvents_EvenIfTheyThrowExceptions()
    {
        var counter = new Counter();
        var loop = new EventLoopBuilder()
            .WithName("TestLoop_ExceptionHandling")
            .AutoStart()
            .Build();

        loop.Post(() => throw new InvalidOperationException("Test error"));
        loop.Post(() => counter.Increment(5));

        loop.Stop();

        Assert.AreEqual(5, counter.Value);
    }
}
