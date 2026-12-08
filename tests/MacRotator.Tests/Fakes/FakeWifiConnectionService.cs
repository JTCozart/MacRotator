using MacRotator.Core;

namespace MacRotator.Tests.Fakes;

public sealed class FakeWifiConnectionService : IWifiConnectionService
{
    public bool IsConnected { get; set; } = true;

    public Task<WifiConnectionState> GetStateAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new WifiConnectionState(IsConnected, IsConnected ? "HomeNet" : null));

    public Task<IReadOnlyList<WifiNetwork>> ListNetworksAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<WifiNetwork>>([]);

    public Task<OperationResult> ConnectAsync(string ssid, CancellationToken cancellationToken) =>
        Task.FromResult(OperationResult.Ok());
}
