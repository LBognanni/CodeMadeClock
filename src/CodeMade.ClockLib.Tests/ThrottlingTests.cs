using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.Tests.TestResources;

namespace CodeMade.ClockLib.Tests;

public class ThrottlingTests
{
    [Test]
    public void WhenThrottlingSyncFunction_ItIsOnlyInvokedOncePerTime()
    {
        var throttleService = new TestThrottleService();
        
        var invokeCount = 0;
        var fn = () => { invokeCount++; };
        var throttledFn = fn.WithThrottling(TimeSpan.FromSeconds(10), throttleService);
        
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(5));
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(10));
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(11));
        
        Assert.That(invokeCount, Is.EqualTo(2));
    }
    
    [Test]
    public void WhenThrottlingMultipleSyncFunctions_ItIsOnlyInvokedOncePerTimePerFunction()
    {
        var throttleService = new TestThrottleService();
        
        var invokeCount = 0;
        var invokeCount2 = 0;
        var fn = () => { invokeCount++; };
        var throttledFn = fn.WithThrottling(TimeSpan.FromSeconds(10), throttleService);
        var fn2 = () => { invokeCount2++; };
        var throttledFn2 = fn2.WithThrottling(TimeSpan.FromSeconds(10), throttleService);
        
        throttledFn();
        throttledFn2();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(5));
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(10));
        throttledFn2();
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(10));
        
        Assert.That(invokeCount, Is.EqualTo(2));
        Assert.That(invokeCount2, Is.EqualTo(2));
    }

    [Test]
    public async Task WhenThrottlingAsyncFunction_ItIsOnlyInvokedOncePerTime()
    {
        var throttleService = new TestThrottleService();
        var invokeCount = 0;
        var fn = async () =>
        {
            await Task.Delay(TimeSpan.FromMilliseconds(100));
            invokeCount++;
        };
        var throttledFn = fn.WithThrottling(TimeSpan.FromSeconds(10), throttleService);
        
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(5));
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(10));
        throttledFn();
        throttleService.AdvanceTime(TimeSpan.FromSeconds(11));
        
        await Task.Delay(TimeSpan.FromMilliseconds(200));
        
        Assert.That(invokeCount, Is.EqualTo(2));
    }
}