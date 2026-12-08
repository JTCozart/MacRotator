namespace MacRotator.Core;

public interface IWifiAdapterGateway
{
    Task<IReadOnlyList<WifiAdapter>> FindWifiAdaptersAsync(CancellationToken cancellationToken);

    /// <summary>Passing null removes the override so the adapter returns to its hardware address.</summary>
    Task SetMacOverrideAsync(WifiAdapter adapter, MacAddress? address, CancellationToken cancellationToken);

    Task RestartAsync(WifiAdapter adapter, CancellationToken cancellationToken);
}

public interface IWifiConnectionService
{
    Task<WifiConnectionState> GetStateAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<WifiNetwork>> ListNetworksAsync(CancellationToken cancellationToken);
    Task<OperationResult> ConnectAsync(string ssid, CancellationToken cancellationToken);
}

public interface IWifiRadioService
{
    Task<bool?> IsOnAsync();
    Task<OperationResult> SetAsync(bool on);
}

public interface IHotspotService
{
    Task<bool> IsOnAsync();
    Task<OperationResult> SetAsync(bool on);
}

public interface IWaiter
{
    Task DelayAsync(TimeSpan duration, CancellationToken cancellationToken);
}

public interface ICommandRunner
{
    Task<CommandOutput> RunAsync(string fileName, string arguments, CancellationToken cancellationToken);
}

public sealed record CommandOutput(int ExitCode, string StandardOutput, string StandardError);
