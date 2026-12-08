using System.Text.RegularExpressions;

namespace MacRotator.Core;

public sealed record MacAddress
{
    private const int HexDigitCount = 12;
    private static readonly Regex Separators = new("[-:.]", RegexOptions.Compiled);

    public string Hex { get; }

    private MacAddress(string hex) => Hex = hex;

    public bool IsLocallyAdministeredUnicast
    {
        get
        {
            var firstOctet = Convert.ToByte(Hex[..2], 16);
            var isLocal = (firstOctet & 0x02) != 0;
            var isUnicast = (firstOctet & 0x01) == 0;
            return isLocal && isUnicast;
        }
    }

    public static MacAddress FromBytes(ReadOnlySpan<byte> bytes) => new(Convert.ToHexString(bytes));

    public static bool TryParse(string? text, out MacAddress address)
    {
        address = null!;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var hex = Separators.Replace(text.Trim(), "").ToUpperInvariant();
        if (hex.Length != HexDigitCount || !hex.All(Uri.IsHexDigit)) return false;

        address = new MacAddress(hex);
        return true;
    }

    public override string ToString() => string.Join("-", Enumerable.Range(0, 6).Select(i => Hex.Substring(i * 2, 2)));
}
