using System;
using ShiftBeep.Models;

namespace ShiftBeep
{
    public interface ITelemetryReader : IDisposable
    {
        TelemetrySnapshot Read();
    }
}
