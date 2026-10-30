namespace CodeMade.Clock.App.Tests;

[TestFixture]
public class TrayAvailabilityTests
{
    private static Task<bool> Unexpected() => throw new AssertionException("The Linux host should not be probed");

    [Test]
    public async Task CheckAsync_WithoutNativeBackend_IsUnavailable()
    {
        Assert.That(await TrayAvailability.CheckAsync(hasBackend: false, isLinux: true, Unexpected), Is.False);
    }

    [Test]
    public async Task CheckAsync_WithBackendOutsideLinux_IsAvailable()
    {
        Assert.That(await TrayAvailability.CheckAsync(hasBackend: true, isLinux: false, Unexpected), Is.True);
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task CheckAsync_OnLinux_UsesTheHostProbe(bool hostRegistered)
    {
        var result = await TrayAvailability.CheckAsync(hasBackend: true, isLinux: true, () => Task.FromResult(hostRegistered));

        Assert.That(result, Is.EqualTo(hostRegistered));
    }

    [Test]
    public async Task CheckAsync_WhenTheProbeFails_IsUnavailable()
    {
        var result = await TrayAvailability.CheckAsync(hasBackend: true, isLinux: true,
            () => throw new InvalidOperationException("No session bus"));

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task CheckAsync_WhenTheProbeHangs_IsUnavailable()
    {
        var result = await TrayAvailability.CheckAsync(hasBackend: true, isLinux: true,
            () => new TaskCompletionSource<bool>().Task, TimeSpan.FromMilliseconds(10));

        Assert.That(result, Is.False);
    }
}
