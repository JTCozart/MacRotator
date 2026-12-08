using System.Text.RegularExpressions;

namespace MacRotator.Core;

public static class WifiAdapterName
{
    // Windows lists each driver binding of a card as its own interface, named "<card>-<binding>-0000".
    private static readonly Regex DriverBinding = new(@"-\d{4}$", RegexOptions.Compiled);

    public static bool IsPhysicalAdapter(string description) =>
        !DriverBinding.IsMatch(description) &&
        !description.Contains("Wi-Fi Direct", StringComparison.OrdinalIgnoreCase);
}
