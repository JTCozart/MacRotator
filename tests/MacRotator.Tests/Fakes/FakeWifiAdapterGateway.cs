using MacRotator.Core;

namespace MacRotator.Tests.Fakes;

public sealed class FakeWifiAdapterGateway : IWifiAdapterGateway
{
    public static readonly MacAddress HardwareAddress = Parse("F4-4E-B4-4D-B9-71");

    public bool DriverIgnoresOverride { get; set; }
    public bool AdapterNeverReturns { get; set; }
    public bool FailToApply { get; set; }
    public List<string> Calls { get; } = [];

    private MacAddress? _override;
    private MacAddress _current = HardwareAddress;
    private bool _isUp = true;

    public WifiAdapter Adapter => new("Wi-Fi", "Test adapter", "{GUID}", _current, _isUp);

    public Task<IReadOnlyList<WifiAdapter>> FindWifiAdaptersAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<WifiAdapter>>([Adapter]);

    public Task SetMacOverrideAsync(WifiAdapter adapter, MacAddress? address, CancellationToken cancellationToken)
    {
        Calls.Add($"set {address?.ToString() ?? "none"}");
        if (FailToApply && address is not null) throw new InvalidOperationException("Access denied");
        _override = address;
        return Task.CompletedTask;
    }

    public Task RestartAsync(WifiAdapter adapter, CancellationToken cancellationToken)
    {
        Calls.Add("restart");
        _current = DriverIgnoresOverride ? HardwareAddress : _override ?? HardwareAddress;
        _isUp = !AdapterNeverReturns;
        return Task.CompletedTask;
    }

    public static MacAddress Parse(string text)
    {
        MacAddress.TryParse(text, out var address);
        return address;
    }
}
