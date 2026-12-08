namespace MacRotator.Core;

public sealed record WifiAdapter(string Name, string Description, string InterfaceId, MacAddress? CurrentMac, bool IsUp);

public sealed record WifiConnectionState(bool IsConnected, string? Ssid);

public sealed record WifiNetwork(string Ssid, int SignalPercent, string Security, bool IsSaved, bool IsConnected);

public sealed record OperationResult(bool Succeeded, string Message)
{
    public static OperationResult Ok(string message = "") => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}

public enum StepState { Pending, Running, Succeeded, Warning, Failed }

public sealed record RotationStep(int Number, string Title, StepState State, string Detail = "");

public sealed record RotationResult(bool Succeeded, MacAddress? NewAddress, bool IsReconnected, string Message);
