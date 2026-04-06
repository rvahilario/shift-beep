#nullable enable
using System;
using System.Collections.Generic;
using ShiftBeep.Models;

namespace ShiftBeep
{
    public sealed class ShiftBeepEngine
    {
        private const int UpshiftFreq   = 2000;
        private const int UpshiftDur    = 80;
        private const int DownshiftFreq = 800;
        private const int DownshiftDur  = 100;
        private const int Hysteresis    = 200;

        private readonly Dictionary<string, CarSpec> _db;
        private readonly ITelemetryReader _reader;
        private readonly Action<int, int> _beepFn;

        private string _currentCar = "";
        private ShiftThresholds? _thresholds;
        private bool _upArmed   = true;
        private bool _downArmed = true;

        public ShiftBeepEngine(
            Dictionary<string, CarSpec> db,
            ITelemetryReader reader,
            Action<int, int> beepFn)
        {
            _db     = db;
            _reader = reader;
            _beepFn = beepFn;
        }

        public TelemetrySnapshot Tick()
        {
            var snap = _reader.Read();

            if (!snap.IsConnected)
                return snap;

            ReloadIfCarChanged(snap.CarName);

            if (_thresholds is null || !_thresholds.HasShifts)
                return snap;

            if (snap.Gear <= 0)
                return snap;

            var rpm  = snap.Rpm;
            var gear = snap.Gear;
            var t    = _thresholds;

            // Upshift — suprime na última marcha
            if (gear < t.Gears)
            {
                if (rpm >= t.RpmUp && _upArmed)
                {
                    _beepFn(UpshiftFreq, UpshiftDur);
                    _upArmed = false;
                }
                else if (rpm < t.RpmUp - Hysteresis)
                {
                    _upArmed = true;
                }
            }

            // Downshift — suprime na primeira marcha
            if (gear > 1)
            {
                if (rpm <= t.RpmDown && _downArmed)
                {
                    _beepFn(DownshiftFreq, DownshiftDur);
                    _downArmed = false;
                }
                else if (rpm > t.RpmDown + Hysteresis)
                {
                    _downArmed = true;
                }
            }

            return snap;
        }

        private void ReloadIfCarChanged(string carName)
        {
            if (carName == _currentCar)
                return;

            _currentCar = carName;
            _upArmed    = true;
            _downArmed  = true;

            var car = VehicleParser.Lookup(_db, carName);
            _thresholds = car is not null ? ThresholdCalculator.Compute(car) : null;
        }
    }
}
