using System;
using System.Collections.Generic;
using ShiftBeep.Models;

namespace ShiftBeep.Tests.Fakes
{
    public class FakeTelemetryReader : ITelemetryReader
    {
        private readonly List<TelemetrySnapshot> _snapshots;
        private int _index;

        public static readonly TelemetrySnapshot Disconnected =
            new TelemetrySnapshot(false, "", 0, 0f);

        public FakeTelemetryReader(List<TelemetrySnapshot> snapshots)
        {
            _snapshots = snapshots;
            _index = 0;
        }

        public TelemetrySnapshot Read()
        {
            var snap = _snapshots[_index];
            if (_index < _snapshots.Count - 1)
                _index++;
            return snap;
        }

        public void Dispose() { }
    }
}
