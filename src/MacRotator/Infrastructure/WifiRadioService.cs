using MacRotator.Core;
using Windows.Devices.Radios;

namespace MacRotator.Infrastructure;

public sealed class WifiRadioService : IWifiRadioService
{
    public async Task<bool?> IsOnAsync()
    {
        var radio = await FindWifiRadioAsync();
        return radio is null ? null : radio.State == RadioState.On;
    }

    public async Task<OperationResult> SetAsync(bool on)
    {
        var radio = await FindWifiRadioAsync();
        if (radio is null) return OperationResult.Fail("No Wi-Fi radio was found.");

        var status = await radio.SetStateAsync(on ? RadioState.On : RadioState.Off);
        return status == RadioAccessStatus.Allowed
            ? OperationResult.Ok(on ? "Wi-Fi is on" : "Wi-Fi is off")
            : OperationResult.Fail($"Windows refused the change ({status}).");
    }

    private static async Task<Radio?> FindWifiRadioAsync()
    {
        if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed) return null;
        var radios = await Radio.GetRadiosAsync();
        return radios.FirstOrDefault(radio => radio.Kind == RadioKind.WiFi);
    }
}
