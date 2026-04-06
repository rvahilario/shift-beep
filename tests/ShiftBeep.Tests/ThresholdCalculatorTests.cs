using System;
using Xunit;
using ShiftBeep.Models;

namespace ShiftBeep.Tests
{
    public class ThresholdCalculatorTests
    {
        // T2.1 — GT car rpm_up=7000 → rpm_down=3850, HasShifts=true
        [Fact]
        public void Compute_GtCar_UsesLowFactor()
        {
            var car = new CarSpec("mx5 mx52016", "Global Mazda MX-5 Cup", 6, 7000);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal(3850, result.RpmDown); // round(7000 * 0.55)
            Assert.True(result.HasShifts);
        }

        // T2.2 — high-rev rpm_up=11700 → rpm_down=6084
        [Fact]
        public void Compute_HighRevCar_UsesHighFactor()
        {
            var car = new CarSpec("dallarair18", "Dallara IR18", 6, 11700);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal(6084, result.RpmDown); // round(11700 * 0.52)
        }

        // T2.3 — boundary: rpm_up=9000 usa fator 0.52 (inclusive)
        [Fact]
        public void Compute_RpmUpExactly9000_UsesHighFactor()
        {
            var car = new CarSpec("testcar", "Test Car", 6, 9000);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal((int)Math.Round(9000 * 0.52), result.RpmDown);
        }

        // T2.4 — boundary: rpm_up=8999 usa fator 0.55
        [Fact]
        public void Compute_RpmUpBelow9000_UsesLowFactor()
        {
            var car = new CarSpec("testcar", "Test Car", 6, 8999);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal((int)Math.Round(8999 * 0.55), result.RpmDown);
        }

        // T2.5 — gears=1 → HasShifts=false, RpmDown=0
        [Fact]
        public void Compute_SingleGearCar_HasNoShifts()
        {
            var car = new CarSpec("dirtsprint winged 305", "Dirt Sprint Car - 305", 1, 8900);

            var result = ThresholdCalculator.Compute(car);

            Assert.False(result.HasShifts);
            Assert.Equal(0, result.RpmDown);
        }

        // T2.6 — RpmDown < RpmUp sempre
        [Fact]
        public void Compute_RpmDown_IsAlwaysLessThanRpmUp()
        {
            var cars = new[]
            {
                new CarSpec("a", "A", 6, 4200),
                new CarSpec("b", "B", 6, 7200),
                new CarSpec("c", "C", 6, 9000),
                new CarSpec("d", "D", 7, 11700),
                new CarSpec("e", "E", 7, 19500),
            };

            foreach (var car in cars)
            {
                var result = ThresholdCalculator.Compute(car);
                Assert.True(result.RpmDown < result.RpmUp,
                    $"{car.Alias}: RpmDown={result.RpmDown} deve ser < RpmUp={result.RpmUp}");
            }
        }

        // T2.7 — função pura: mesmo input → mesmo output
        [Fact]
        public void Compute_SameInput_ReturnsSameResult()
        {
            var car = new CarSpec("mx5 mx52016", "Global Mazda MX-5 Cup", 6, 7200);

            var r1 = ThresholdCalculator.Compute(car);
            var r2 = ThresholdCalculator.Compute(car);

            Assert.Equal(r1, r2);
        }

        // T2.8 — rpm_up=19500 (Dallara iR-01) → rpm_down=10140
        [Fact]
        public void Compute_DallaraIR01_CorrectDownshiftRpm()
        {
            var car = new CarSpec("dallarair01", "Dallara iR-01", 7, 19500);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal(10140, result.RpmDown); // round(19500 * 0.52)
        }

        // T2.9 — rpm_up=4200 (Audi R18 diesel) → usa 0.55 → rpm_down=2310
        [Fact]
        public void Compute_AudiR18_UsesLowFactor()
        {
            var car = new CarSpec("audir18", "Audi R18", 6, 4200);

            var result = ThresholdCalculator.Compute(car);

            Assert.Equal(2310, result.RpmDown); // round(4200 * 0.55)
        }
    }
}
