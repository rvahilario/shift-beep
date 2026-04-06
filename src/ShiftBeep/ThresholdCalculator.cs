using System;
using ShiftBeep.Models;

namespace ShiftBeep
{
    public static class ThresholdCalculator
    {
        private const int HighRevThreshold = 9000;
        private const double FactorHigh = 0.52;
        private const double FactorLow  = 0.55;

        public static ShiftThresholds Compute(CarSpec car)
        {
            if (car.Gears == 1)
                return new ShiftThresholds(car.RpmUp, 0, car.Gears, HasShifts: false);

            var factor = car.RpmUp >= HighRevThreshold ? FactorHigh : FactorLow;
            var rpmDown = (int)Math.Round(car.RpmUp * factor);

            return new ShiftThresholds(car.RpmUp, rpmDown, car.Gears, HasShifts: true);
        }
    }
}
