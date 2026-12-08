using MacRotator.Core;
using MacRotator.Tests.Fakes;

namespace MacRotator.Tests;

public class MacRotationWorkflowTests
{
    private readonly FakeWifiAdapterGateway _gateway = new();
    private readonly FakeWifiConnectionService _connection = new();
    private readonly FakeWaiter _waiter = new();
    private readonly RecordingProgress _progress = new();

    private Task<RotationResult> Rotate() =>
        new MacRotationWorkflow(_gateway, _connection, new MacAddressGenerator(new Random(7)), _waiter)
            .RotateAsync(_gateway.Adapter, _progress, CancellationToken.None);

    [Fact]
    public async Task ARotationThatWorksReportsEveryStepAndTheNewAddress()
    {
        var result = await Rotate();

        Assert.True(result.Succeeded);
        Assert.True(result.IsReconnected);
        Assert.NotEqual(FakeWifiAdapterGateway.HardwareAddress, result.NewAddress);
        Assert.Equal(result.NewAddress, _gateway.Adapter.CurrentMac);
        for (var step = 0; step < MacRotationWorkflow.StepTitles.Count; step++)
            Assert.Equal(StepState.Succeeded, _progress.FinalStateOf(step));
    }

    [Fact]
    public async Task WhenTheDriverIgnoresTheChange_TheRotationFailsAtValidationAndRestoresTheOriginal()
    {
        _gateway.DriverIgnoresOverride = true;

        var result = await Rotate();

        Assert.False(result.Succeeded);
        Assert.Equal(StepState.Failed, _progress.FinalStateOf(4));
        Assert.Equal("set none", _gateway.Calls[^2]);
        Assert.Contains("original address was restored", result.Message);
    }

    [Fact]
    public async Task WhenTheAdapterNeverReturns_TheRotationFailsWaitingForIt()
    {
        _gateway.AdapterNeverReturns = true;

        var result = await Rotate();

        Assert.False(result.Succeeded);
        Assert.Equal(StepState.Failed, _progress.FinalStateOf(3));
        Assert.True(_waiter.WaitCount > 0);
    }

    [Fact]
    public async Task WhenTheAddressCannotBeWritten_NothingIsRestartedOrReverted()
    {
        _gateway.FailToApply = true;

        var result = await Rotate();

        Assert.False(result.Succeeded);
        Assert.Equal(StepState.Failed, _progress.FinalStateOf(1));
        Assert.DoesNotContain("restart", _gateway.Calls);
    }

    [Fact]
    public async Task WhenWifiDoesNotReconnect_TheRotationStillSucceedsWithAWarning()
    {
        _connection.IsConnected = false;

        var result = await Rotate();

        Assert.True(result.Succeeded);
        Assert.False(result.IsReconnected);
        Assert.Equal(StepState.Warning, _progress.FinalStateOf(5));
    }
}
