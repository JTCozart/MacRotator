using MacRotator.Core;

namespace MacRotator.Infrastructure;

public sealed class NetshWifiConnectionService : IWifiConnectionService
{
    private const string Netsh = "netsh.exe";
    private readonly ICommandRunner _commands;

    public NetshWifiConnectionService(ICommandRunner commands) => _commands = commands;

    public async Task<WifiConnectionState> GetStateAsync(CancellationToken cancellationToken)
    {
        var output = await _commands.RunAsync(Netsh, "wlan show interfaces", cancellationToken);
        return NetshParser.ParseInterfaceState(output.StandardOutput);
    }

    public async Task<IReadOnlyList<WifiNetwork>> ListNetworksAsync(CancellationToken cancellationToken)
    {
        var saved = NetshParser.ParseSavedProfiles((await _commands.RunAsync(Netsh, "wlan show profiles", cancellationToken)).StandardOutput);
        var visible = NetshParser.ParseVisibleNetworks((await _commands.RunAsync(Netsh, "wlan show networks mode=bssid", cancellationToken)).StandardOutput);
        var current = await GetStateAsync(cancellationToken);

        return visible
            .Select(network => new WifiNetwork(network.Ssid, network.SignalPercent, network.Security,
                saved.Contains(network.Ssid, StringComparer.OrdinalIgnoreCase),
                current.IsConnected && string.Equals(current.Ssid, network.Ssid, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(network => network.IsConnected)
            .ThenByDescending(network => network.IsSaved)
            .ThenByDescending(network => network.SignalPercent)
            .ToList();
    }

    public async Task<OperationResult> ConnectAsync(string ssid, CancellationToken cancellationToken)
    {
        var safeName = ssid.Replace("\"", "");
        var result = await _commands.RunAsync(Netsh, $"wlan connect name=\"{safeName}\"", cancellationToken);
        return result.ExitCode == 0 && !result.StandardOutput.Contains("failed", StringComparison.OrdinalIgnoreCase)
            ? OperationResult.Ok($"Connecting to {ssid}")
            : OperationResult.Fail(result.StandardOutput.Trim().Length > 0 ? result.StandardOutput.Trim() : result.StandardError.Trim());
    }
}
