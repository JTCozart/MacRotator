using MacRotator.Core;

namespace MacRotator.Tests;

public class MacAddressGeneratorTests
{
    [Fact]
    public void EveryGeneratedAddressIsLocallyAdministeredAndUnicast()
    {
        var generator = new MacAddressGenerator(new Random(1234));

        for (var i = 0; i < 2000; i++) Assert.True(generator.Generate().IsLocallyAdministeredUnicast);
    }

    [Fact]
    public void SuccessiveAddressesDiffer()
    {
        var generator = new MacAddressGenerator(new Random(1234));

        Assert.NotEqual(generator.Generate(), generator.Generate());
    }
}
