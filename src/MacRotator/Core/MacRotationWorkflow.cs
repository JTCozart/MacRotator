namespace MacRotator.Core;

public sealed class MacRotationWorkflow
{
    public static readonly IReadOnlyList<string> StepTitles =
    [
        "Create a random address",
        "Apply it to the adapter",
        "Restart the adapter",
        "Wait for the adapter to return",
        "Check the new address took effect",
        "Wait for Wi-Fi to reconnect",
    ];

    private const int GenerateStep = 0;
    private const int ApplyStep = 1;
    private const int RestartStep = 2;
    private const int WaitForAdapterStep = 3;
    private const int ValidateStep = 4;
    private const int ReconnectStep = 5;

    private const int AdapterWaitAttempts = 30;
    private const int ReconnectWaitAttempts = 20;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);

    private readonly IWifiAdapterGateway _adapters;
    private readonly IWifiConnectionService _connection;
    private readonly MacAddressGenerator _generator;
    private readonly IWaiter _waiter;

    public MacRotationWorkflow(IWifiAdapterGateway adapters, IWifiConnectionService connection,
        MacAddressGenerator generator, IWaiter waiter)
    {
        _adapters = adapters;
        _connection = connection;
        _generator = generator;
        _waiter = waiter;
    }

    public async Task<RotationResult> RotateAsync(WifiAdapter adapter, IProgress<RotationStep> progress,
        CancellationToken cancellationToken)
    {
        var step = GenerateStep;
        MacAddress? target = null;
        var overrideApplied = false;

        try
        {
            Report(progress, step, StepState.Running);
            target = _generator.Generate();
            Report(progress, step, StepState.Succeeded, target.ToString());

            step = ApplyStep;
            Report(progress, step, StepState.Running);
            await _adapters.SetMacOverrideAsync(adapter, target, cancellationToken);
            overrideApplied = true;
            Report(progress, step, StepState.Succeeded);

            step = RestartStep;
            Report(progress, step, StepState.Running);
            await _adapters.RestartAsync(adapter, cancellationToken);
            Report(progress, step, StepState.Succeeded);

            step = WaitForAdapterStep;
            Report(progress, step, StepState.Running);
            var returned = await WaitForAdapterAsync(adapter, cancellationToken);
            if (returned is null) return await FailAsync(progress, step, "The adapter did not come back in time.", adapter, overrideApplied, cancellationToken);
            Report(progress, step, StepState.Succeeded);

            step = ValidateStep;
            Report(progress, step, StepState.Running);
            if (returned.CurrentMac != target)
            {
                var seen = returned.CurrentMac?.ToString() ?? "unknown";
                return await FailAsync(progress, step,
                    $"The adapter reports {seen}, not {target}. This driver may ignore address changes.",
                    adapter, overrideApplied, cancellationToken);
            }
            Report(progress, step, StepState.Succeeded, $"Adapter now reports {target}");

            step = ReconnectStep;
            Report(progress, step, StepState.Running);
            var state = await WaitForConnectionAsync(cancellationToken);
            if (state.IsConnected)
            {
                Report(progress, step, StepState.Succeeded, $"Connected to {state.Ssid}");
                return new RotationResult(true, target, true, $"Address changed to {target}.");
            }

            Report(progress, step, StepState.Warning, "Not connected yet. Pick a network below.");
            return new RotationResult(true, target, false, $"Address changed to {target}. Pick a network to reconnect.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            return await FailAsync(progress, step, exception.Message, adapter, overrideApplied, CancellationToken.None);
        }
    }

    private async Task<RotationResult> FailAsync(IProgress<RotationStep> progress, int step, string reason,
        WifiAdapter adapter, bool overrideApplied, CancellationToken cancellationToken)
    {
        Report(progress, step, StepState.Failed, reason);
        var message = reason;

        if (overrideApplied)
        {
            message += await TryRevertAsync(adapter, cancellationToken);
        }

        return new RotationResult(false, null, false, message);
    }

    private async Task<string> TryRevertAsync(WifiAdapter adapter, CancellationToken cancellationToken)
    {
        try
        {
            await _adapters.SetMacOverrideAsync(adapter, null, cancellationToken);
            await _adapters.RestartAsync(adapter, cancellationToken);
            return " The original address was restored.";
        }
        catch (Exception exception)
        {
            return $" Restoring the original address failed: {exception.Message}";
        }
    }

    private async Task<WifiAdapter?> WaitForAdapterAsync(WifiAdapter adapter, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < AdapterWaitAttempts; attempt++)
        {
            var adapters = await _adapters.FindWifiAdaptersAsync(cancellationToken);
            var match = adapters.FirstOrDefault(a => a.InterfaceId == adapter.InterfaceId);
            if (match is { IsUp: true }) return match;
            await _waiter.DelayAsync(PollInterval, cancellationToken);
        }

        return null;
    }

    private async Task<WifiConnectionState> WaitForConnectionAsync(CancellationToken cancellationToken)
    {
        var state = new WifiConnectionState(false, null);
        for (var attempt = 0; attempt < ReconnectWaitAttempts; attempt++)
        {
            state = await _connection.GetStateAsync(cancellationToken);
            if (state.IsConnected) return state;
            await _waiter.DelayAsync(PollInterval, cancellationToken);
        }

        return state;
    }

    private static void Report(IProgress<RotationStep> progress, int step, StepState state, string detail = "") =>
        progress.Report(new RotationStep(step, StepTitles[step], state, detail));
}
