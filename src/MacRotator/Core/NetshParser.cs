using System.Text.RegularExpressions;

namespace MacRotator.Core;

/// <summary>Reads the English output of netsh wlan. Other display languages are not supported yet.</summary>
public static class NetshParser
{
    private static readonly Regex StateLine = new(@"^\s*State\s*:\s*(.+?)\s*$", RegexOptions.Multiline);
    private static readonly Regex SsidLine = new(@"^\s*SSID\s*:\s*(.+?)\s*$", RegexOptions.Multiline);
    private static readonly Regex ProfileLine = new(@"^\s*(?:All User|User) Profile\s*:\s*(.+?)\s*$", RegexOptions.Multiline);
    private static readonly Regex NetworkHeader = new(@"^SSID \d+ : (.*?)\s*$");
    private static readonly Regex AuthenticationLine = new(@"^\s*Authentication\s*:\s*(.+?)\s*$");
    private static readonly Regex SignalLine = new(@"^\s*Signal\s*:\s*(\d+)%");

    public static WifiConnectionState ParseInterfaceState(string output)
    {
        var state = StateLine.Match(output);
        var isConnected = state.Success && state.Groups[1].Value.Equals("connected", StringComparison.OrdinalIgnoreCase);
        var ssid = SsidLine.Match(output);
        return new WifiConnectionState(isConnected, isConnected && ssid.Success ? ssid.Groups[1].Value : null);
    }

    public static IReadOnlyList<string> ParseSavedProfiles(string output) =>
        ProfileLine.Matches(output).Select(match => match.Groups[1].Value).Distinct().ToList();

    public static IReadOnlyList<VisibleNetwork> ParseVisibleNetworks(string output)
    {
        var networks = new List<VisibleNetwork>();
        string? ssid = null;
        var security = "";
        var signal = -1;

        foreach (var line in output.Split('\n').Select(l => l.TrimEnd('\r')))
        {
            var header = NetworkHeader.Match(line);
            if (header.Success)
            {
                AddIfComplete();
                ssid = header.Groups[1].Value;
                security = "";
                signal = -1;
                continue;
            }

            var authentication = AuthenticationLine.Match(line);
            if (authentication.Success && security.Length == 0) security = authentication.Groups[1].Value;

            var strength = SignalLine.Match(line);
            if (strength.Success && signal < 0) signal = int.Parse(strength.Groups[1].Value);
        }

        AddIfComplete();
        return networks;

        void AddIfComplete()
        {
            if (!string.IsNullOrWhiteSpace(ssid)) networks.Add(new VisibleNetwork(ssid, Math.Max(signal, 0), security));
        }
    }
}

public sealed record VisibleNetwork(string Ssid, int SignalPercent, string Security);
