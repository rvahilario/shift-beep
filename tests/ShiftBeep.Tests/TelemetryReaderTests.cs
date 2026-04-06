using System.Collections.Generic;
using Xunit;
using ShiftBeep.Models;
using ShiftBeep.Tests.Fakes;

namespace ShiftBeep.Tests
{
    public class TelemetryReaderTests
    {
        private static TelemetrySnapshot Connected(string car, int gear, float rpm) =>
            new TelemetrySnapshot(true, car, gear, rpm);

        // T3.1 — retorna snapshots em sequência
        [Fact]
        public void Read_MultipleSnapshots_ReturnsInSequence()
        {
            var snapshots = new List<TelemetrySnapshot>
            {
                Connected("mx5 mx52016", 1, 3000f),
                Connected("mx5 mx52016", 2, 5000f),
                Connected("mx5 mx52016", 3, 7000f),
            };
            var reader = new FakeTelemetryReader(snapshots);

            Assert.Equal(snapshots[0], reader.Read());
            Assert.Equal(snapshots[1], reader.Read());
            Assert.Equal(snapshots[2], reader.Read());
        }

        // T3.2 — repete o último snapshot ao esgotar a lista
        [Fact]
        public void Read_AfterListExhausted_RepeatsLastSnapshot()
        {
            var snapshots = new List<TelemetrySnapshot>
            {
                Connected("mx5 mx52016", 1, 3000f),
                Connected("mx5 mx52016", 2, 5000f),
            };
            var reader = new FakeTelemetryReader(snapshots);

            reader.Read(); // 1st
            reader.Read(); // 2nd (last)
            var third = reader.Read();
            var fourth = reader.Read();

            Assert.Equal(snapshots[1], third);
            Assert.Equal(snapshots[1], fourth);
        }

        // T3.3 — snapshot desconectado tem valores neutros
        [Fact]
        public void Disconnected_Snapshot_HasNeutralValues()
        {
            var snap = FakeTelemetryReader.Disconnected;

            Assert.False(snap.IsConnected);
            Assert.Equal("", snap.CarName);
            Assert.Equal(0, snap.Gear);
            Assert.Equal(0f, snap.Rpm);
        }

        // T3.4 — TelemetrySnapshot é record com propriedades nomeadas
        [Fact]
        public void TelemetrySnapshot_Properties_AreAccessibleByName()
        {
            var snap = new TelemetrySnapshot(true, "mx5 mx52016", 3, 6800f);

            Assert.True(snap.IsConnected);
            Assert.Equal("mx5 mx52016", snap.CarName);
            Assert.Equal(3, snap.Gear);
            Assert.Equal(6800f, snap.Rpm);
        }

        // T3.5 — FakeTelemetryReader implementa ITelemetryReader
        [Fact]
        public void FakeTelemetryReader_ImplementsITelemetryReader()
        {
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                FakeTelemetryReader.Disconnected
            });

            Assert.IsAssignableFrom<ITelemetryReader>(reader);
        }

        // T3.6 — Dispose() não lança exceção
        [Fact]
        public void Dispose_DoesNotThrow()
        {
            var reader = new FakeTelemetryReader(new List<TelemetrySnapshot>
            {
                FakeTelemetryReader.Disconnected
            });

            var ex = Record.Exception(() => reader.Dispose());

            Assert.Null(ex);
        }

        // T3.7 — duas chamadas com dois itens retornam snapshots diferentes
        [Fact]
        public void Read_TwoItems_ReturnsDifferentSnapshots()
        {
            var snapshots = new List<TelemetrySnapshot>
            {
                Connected("mx5 mx52016", 1, 3000f),
                Connected("mx5 mx52016", 2, 6000f),
            };
            var reader = new FakeTelemetryReader(snapshots);

            var first  = reader.Read();
            var second = reader.Read();

            Assert.NotEqual(first, second);
        }
    }
}
