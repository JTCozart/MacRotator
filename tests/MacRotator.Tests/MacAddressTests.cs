using MacRotator.Core;

namespace MacRotator.Tests;

public class MacAddressTests
{
    [Theory]
    [InlineData("02-AB-CD-EF-01-23")]
    [InlineData("02:ab:cd:ef:01:23")]
    [InlineData("02abcdef0123")]
    [InlineData("02AB.CDEF.0123")]
    public void CommonWritingsOfTheSameAddressAreEqual(string text)
    {
        Assert.True(MacAddress.TryParse(text, out var address));
        Assert.Equal("02-AB-CD-EF-01-23", address.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("02-AB-CD-EF-01")]
    [InlineData("02-AB-CD-EF-01-2G")]
    public void TextThatIsNotAnAddressIsRefused(string? text) =>
        Assert.False(MacAddress.TryParse(text, out _));

    [Theory]
    [InlineData("02-00-00-00-00-00", true)]
    [InlineData("06-00-00-00-00-00", true)]
    [InlineData("F4-4E-B4-4D-B9-71", false)]
    [InlineData("03-00-00-00-00-00", false)]
    public void OnlyLocalUnicastAddressesAreFlaggedAsSafe(string text, bool expected)
    {
        MacAddress.TryParse(text, out var address);
        Assert.Equal(expected, address.IsLocallyAdministeredUnicast);
    }
}
