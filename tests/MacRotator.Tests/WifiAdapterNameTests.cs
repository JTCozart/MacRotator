using MacRotator.Core;

namespace MacRotator.Tests;

public class WifiAdapterNameTests
{
    [Fact]
    public void ThePhysicalCardIsAccepted() =>
        Assert.True(WifiAdapterName.IsPhysicalAdapter("Intel(R) Wi-Fi 6E AX211 160MHz"));

    [Theory]
    [InlineData("Intel(R) Wi-Fi 6E AX211 160MHz-WFP Native MAC Layer LightWeight Filter-0000")]
    [InlineData("Intel(R) Wi-Fi 6E AX211 160MHz-Virtual WiFi Filter Driver-0000")]
    [InlineData("Intel(R) Wi-Fi 6E AX211 160MHz-QoS Packet Scheduler-0000")]
    [InlineData("Microsoft Wi-Fi Direct Virtual Adapter")]
    [InlineData("Microsoft Wi-Fi Direct Virtual Adapter #2")]
    public void FilterBindingsAndWifiDirectCopiesAreRejected(string description) =>
        Assert.False(WifiAdapterName.IsPhysicalAdapter(description));
}
