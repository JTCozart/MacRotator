namespace MacRotator.Core;

public sealed class MacAddressGenerator
{
    private const int OctetCount = 6;
    private const byte LocallyAdministeredBit = 0x02;
    private const byte MulticastBit = 0x01;

    private readonly Random _random;

    public MacAddressGenerator(Random random) => _random = random;

    public MacAddress Generate()
    {
        var octets = new byte[OctetCount];
        _random.NextBytes(octets);
        octets[0] = (byte)((octets[0] | LocallyAdministeredBit) & ~MulticastBit);
        return MacAddress.FromBytes(octets);
    }
}
