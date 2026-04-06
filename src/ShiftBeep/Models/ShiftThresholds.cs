namespace ShiftBeep.Models
{
    public sealed record ShiftThresholds(int RpmUp, int RpmDown, int Gears, bool HasShifts);
}
