using System;
using System.Collections.Generic;
using Xunit;
using ShiftBeep.Models;
using ShiftBeep.Tests.Fakes;

namespace ShiftBeep.Tests
{
    public class EngineTests
    {
        // Carro de teste: MX-5 (rpm_up=7200, rpm_down=3960, gears=6)
        private static readonly Dictionary<string, CarSpec> TestDb = VehicleParser.Parse(
            "mx5 mx52016,Global Mazda MX-5 Cup,6,7200\n" +
            "dirtsprint winged 305,Dirt Sprint Car - 305,1,8900");

        private static TelemetrySnapshot Snap(string car, int gear, float rpm) =>
            new TelemetrySnapshot(true, car, gear, rpm);

        private static (List<(int freq, int dur)> log, Action<int, int> fn) BeepLog()
        {
            var log = new List<(int, int)>();
            return (log, (f, d) => log.Add((f, d)));
        }

        // T4.1 — IsConnected=false → nenhum beep
        [Fact]
        public void Tick_Disconnected_NoBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                FakeTelemetryReader.Disconnected
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();

            Assert.Empty(log);
        }

        // T4.2 — Carro não está no DB → sem beep, sem exception
        [Fact]
        public void Tick_UnknownCar_NoBeepNoException()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("carro_inexistente", 3, 9000f)
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            var ex = Record.Exception((Action)(() => engine.Tick()));

            Assert.Null(ex);
            Assert.Empty(log);
        }

        // T4.3 — HasShifts=false (gears=1) → sem beep
        [Fact]
        public void Tick_SingleGearCar_NoBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("dirtsprint winged 305", 1, 9000f)
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();

            Assert.Empty(log);
        }

        // T4.4 — RPM sobe através de RpmUp → exatamente 1 beep upshift (2000 Hz)
        [Fact]
        public void Tick_RpmCrossesUpThreshold_FiresOneUpshiftBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),  // abaixo — arma
                Snap("mx5 mx52016", 3, 7300f),  // acima  — dispara
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();

            Assert.Single(log);
            Assert.Equal(2000, log[0].freq);
        }

        // T4.5 — RPM sobe de novo sem re-armar → sem segundo beep
        [Fact]
        public void Tick_RpmCrossesUpTwiceWithoutRearming_FiresOnce()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),  // arma
                Snap("mx5 mx52016", 3, 7300f),  // dispara → desarma
                Snap("mx5 mx52016", 3, 7100f),  // ainda acima de rpm_up-200=7000 → não re-arma
                Snap("mx5 mx52016", 3, 7400f),  // sobe de novo — não dispara
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();
            engine.Tick();
            engine.Tick();

            Assert.Single(log);
        }

        // T4.6 — RPM desce abaixo de RpmUp-200 → re-arma; próxima subida dispara novamente
        [Fact]
        public void Tick_RpmDropsBelowHysteresis_RearmsUpshift()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),  // arma
                Snap("mx5 mx52016", 3, 7300f),  // dispara → desarma
                Snap("mx5 mx52016", 3, 6800f),  // abaixo de 7000 (7200-200) → re-arma
                Snap("mx5 mx52016", 3, 7300f),  // dispara novamente
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();
            engine.Tick();
            engine.Tick();

            Assert.Equal(2, log.Count);
            Assert.All(log, entry => Assert.Equal(2000, entry.freq));
        }

        // T4.7 — RPM desce abaixo de RpmDown → exatamente 1 beep downshift (800 Hz)
        [Fact]
        public void Tick_RpmCrossesDownThreshold_FiresOneDownshiftBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),  // acima de rpm_down=3960 — arma
                Snap("mx5 mx52016", 3, 3800f),  // abaixo — dispara
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();

            Assert.Single(log);
            Assert.Equal(800, log[0].freq);
        }

        // T4.8 — RPM desce de novo sem re-armar → sem segundo beep
        [Fact]
        public void Tick_RpmCrossesDownTwiceWithoutRearming_FiresOnce()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),  // arma
                Snap("mx5 mx52016", 3, 3800f),  // dispara → desarma
                Snap("mx5 mx52016", 3, 4050f),  // ainda abaixo de rpm_down+200=4160 → não re-arma
                Snap("mx5 mx52016", 3, 3700f),  // desce de novo — não dispara
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();
            engine.Tick();
            engine.Tick();

            Assert.Single(log);
        }

        // T4.9 — Troca de carro → estado resetado, novos thresholds
        [Fact]
        public void Tick_CarChange_ResetsStateAndLoadsNewThresholds()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 7300f),  // MX-5 acima de 7200 — dispara
                Snap("mx5 mx52016", 3, 7300f),  // mesmo carro, desarmado — não dispara
                Snap("mx5 mx52016", 3, 5000f),  // desce — re-arma no MX-5
                Snap("mx5 mx52016", 3, 7300f),  // dispara novamente
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick(); // dispara (1)
            engine.Tick(); // não dispara
            engine.Tick(); // re-arma
            engine.Tick(); // dispara (2)

            Assert.Equal(2, log.Count);
        }

        // T4.10 — Gear == Gears (última marcha) → suprime beep de upshift
        [Fact]
        public void Tick_GearIsMax_SuppressesUpshiftBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 6, 5000f),  // 6ª = última marcha do MX-5, arma
                Snap("mx5 mx52016", 6, 7300f),  // acima de RpmUp, mas última marcha
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();

            Assert.Empty(log);
        }

        // T4.11 — Gear == 0 (neutro) ou -1 (ré) → suprime ambos os beeps
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Tick_NeutralOrReverse_SuppressesBothBeeps(int gear)
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", gear, 7300f),
                Snap("mx5 mx52016", gear, 3800f),
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();

            Assert.Empty(log);
        }

        // T4.12 — Gear == 1 (primeira) → suprime beep de downshift
        [Fact]
        public void Tick_GearIsFirst_SuppressesDownshiftBeep()
        {
            var (log, beep) = BeepLog();
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 1, 5000f),  // 1ª marcha, arma
                Snap("mx5 mx52016", 1, 3800f),  // abaixo de RpmDown, mas 1ª marcha
            });
            var engine = new ShiftBeepEngine(TestDb, reader, beep);

            engine.Tick();
            engine.Tick();

            Assert.Empty(log);
        }

        // T4.13 — Tick() é o único método público do engine
        [Fact]
        public void Engine_OnlyPublicMethod_IsTick()
        {
            var methods = typeof(ShiftBeepEngine).GetMethods(
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.DeclaredOnly);

            Assert.Single(methods);
            Assert.Equal("Tick", methods[0].Name);
        }

        // T4.14 — Sem estado estático — instâncias independentes não interferem
        [Fact]
        public void Engine_TwoInstances_DoNotShareState()
        {
            var (log1, beep1) = BeepLog();
            var (log2, beep2) = BeepLog();

            var reader1 = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),
                Snap("mx5 mx52016", 3, 7300f),
            });
            var reader2 = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                Snap("mx5 mx52016", 3, 5000f),
            });

            var engine1 = new ShiftBeepEngine(TestDb, reader1, beep1);
            var engine2 = new ShiftBeepEngine(TestDb, reader2, beep2);

            engine1.Tick();
            engine1.Tick(); // dispara beep1
            engine2.Tick(); // não dispara beep2

            Assert.Single(log1);
            Assert.Empty(log2);
        }
    }
}
