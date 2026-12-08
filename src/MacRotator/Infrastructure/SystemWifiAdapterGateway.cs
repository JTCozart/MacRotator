using System.Net.NetworkInformation;
using MacRotator.Core;
using Microsoft.Win32;

namespace MacRotator.Infrastructure;

public sealed class SystemWifiAdapterGateway : IWifiAdapterGateway
{
    private const string NetworkClassKeyPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}";
    private const string OverrideValueName = "NetworkAddress";
    private const string InstanceIdValueName = "NetCfgInstanceId";

    private readonly ICommandRunner _commands;

    public SystemWifiAdapterGateway(ICommandRunner commands) => _commands = commands;

    public Task<IReadOnlyList<WifiAdapter>> FindWifiAdaptersAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<WifiAdapter> adapters = NetworkInterface.GetAllNetworkInterfaces()
            .Where(nic => nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
            .Where(nic => nic.OperationalStatus == OperationalStatus.Up)
            .Where(nic => WifiAdapterName.IsPhysicalAdapter(nic.Description))
            .Select(ToAdapter)
            .ToList();
        return Task.FromResult(adapters);
    }

    public Task SetMacOverrideAsync(WifiAdapter adapter, MacAddress? address, CancellationToken cancellationToken)
    {
        using var driverKey = OpenDriverKey(adapter.InterfaceId)
            ?? throw new InvalidOperationException("Could not find this adapter's driver settings. Run the app as administrator.");

        if (address is null) driverKey.DeleteValue(OverrideValueName, throwOnMissingValue: false);
        else driverKey.SetValue(OverrideValueName, address.Hex, RegistryValueKind.String);

        return Task.CompletedTask;
    }

    public async Task RestartAsync(WifiAdapter adapter, CancellationToken cancellationToken)
    {
        var safeName = adapter.Name.Replace("'", "''");
        var result = await _commands.RunAsync("powershell.exe",
            $"-NoProfile -NonInteractive -Command \"Restart-NetAdapter -Name '{safeName}' -Confirm:$false\"",
            cancellationToken);

        if (result.ExitCode != 0)
            throw new InvalidOperationException($"Restarting the adapter failed: {result.StandardError.Trim()}");
    }

    private static WifiAdapter ToAdapter(NetworkInterface nic)
    {
        var bytes = nic.GetPhysicalAddress().GetAddressBytes();
        MacAddress? mac = bytes.Length == 6 ? MacAddress.FromBytes(bytes) : null;
        return new WifiAdapter(nic.Name, nic.Description, nic.Id, mac, nic.OperationalStatus == OperationalStatus.Up);
    }

    private static RegistryKey? OpenDriverKey(string interfaceId)
    {
        using var classKey = Registry.LocalMachine.OpenSubKey(NetworkClassKeyPath);
        if (classKey is null) return null;

        foreach (var subKeyName in classKey.GetSubKeyNames().Where(name => name.All(char.IsDigit)))
        {
            var candidate = classKey.OpenSubKey(subKeyName, writable: true);
            if (candidate?.GetValue(InstanceIdValueName) is string id && id.Equals(interfaceId, StringComparison.OrdinalIgnoreCase))
                return candidate;
            candidate?.Dispose();
        }

        return null;
    }
}
