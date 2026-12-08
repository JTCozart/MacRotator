using MacRotator.Core;
using Windows.Networking.Connectivity;
using Windows.Networking.NetworkOperators;

namespace MacRotator.Infrastructure;

public sealed class MobileHotspotService : IHotspotService
{
    public async Task<bool> IsOnAsync()
    {
        var manager = CreateManager();
        return await Task.FromResult(manager?.TetheringOperationalState == TetheringOperationalState.On);
    }

    public async Task<OperationResult> SetAsync(bool on)
    {
        var manager = CreateManager();
        if (manager is null) return OperationResult.Fail("The hotspot needs an internet connection to share. Connect first.");

        var result = on ? await manager.StartTetheringAsync() : await manager.StopTetheringAsync();
        return result.Status == TetheringOperationStatus.Success
            ? OperationResult.Ok(on ? "Hotspot is on" : "Hotspot is off")
            : OperationResult.Fail($"Hotspot change failed: {result.AdditionalErrorMessage ?? result.Status.ToString()}");
    }

    private static NetworkOperatorTetheringManager? CreateManager()
    {
        var profile = NetworkInformation.GetInternetConnectionProfile();
        return profile is null ? null : NetworkOperatorTetheringManager.CreateFromConnectionProfile(profile);
    }
}
