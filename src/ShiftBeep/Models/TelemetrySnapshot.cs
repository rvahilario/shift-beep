namespace ShiftBeep.Models
{
    public sealed record TelemetrySnapshot(bool IsConnected, string CarName, int Gear, float Rpm);
}
