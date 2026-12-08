using MacRotator.Core;

namespace MacRotator.Tests;

public class NetshParserTests
{
    private const string ConnectedInterface = """
        There is 1 interface on the system:

            Name                   : Wi-Fi 3
            State                  : connected
            SSID                   : HomeNet
            BSSID                  : aa:bb:cc:dd:ee:ff
        """;

    private const string DisconnectedInterface = """
            Name                   : Wi-Fi 3
            State                  : disconnected
        """;

    private const string VisibleNetworks = """
        SSID 1 : HomeNet
            Network type            : Infrastructure
            Authentication          : WPA2-Personal
            BSSID 1                 : aa:bb:cc:dd:ee:ff
                 Signal             : 88%
            BSSID 2                 : aa:bb:cc:dd:ee:00
                 Signal             : 40%

        SSID 2 : CoffeeShop
            Authentication          : Open
            BSSID 1                 : 11:22:33:44:55:66
                 Signal             : 61%
        """;

    [Fact]
    public void ConnectedStateCarriesTheNetworkName()
    {
        var state = NetshParser.ParseInterfaceState(ConnectedInterface);

        Assert.True(state.IsConnected);
        Assert.Equal("HomeNet", state.Ssid);
    }

    [Fact]
    public void DisconnectedStateHasNoNetworkName()
    {
        var state = NetshParser.ParseInterfaceState(DisconnectedInterface);

        Assert.False(state.IsConnected);
        Assert.Null(state.Ssid);
    }

    [Fact]
    public void SavedProfilesAreListedOncePerName() =>
        Assert.Equal(["HomeNet", "Office"], NetshParser.ParseSavedProfiles("""
            Profiles on interface Wi-Fi 3:

                All User Profile     : HomeNet
                All User Profile     : Office
                All User Profile     : HomeNet
            """));

    [Fact]
    public void VisibleNetworksKeepTheirFirstSignalAndSecurity()
    {
        var networks = NetshParser.ParseVisibleNetworks(VisibleNetworks);

        Assert.Equal(2, networks.Count);
        Assert.Equal(new VisibleNetwork("HomeNet", 88, "WPA2-Personal"), networks[0]);
        Assert.Equal(new VisibleNetwork("CoffeeShop", 61, "Open"), networks[1]);
    }
}
