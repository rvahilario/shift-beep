using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using ShiftBeep.Models;

namespace ShiftBeep.Tests
{
    public class VehicleParserTests
    {
        // T1.1 — dois carros bem-formados retornam dict com ambas as chaves
        [Fact]
        public void Parse_TwoValidCars_ReturnsBothEntries()
        {
            var text = "mx5 mx52016,Global Mazda MX-5 Cup,6,7200\n" +
                       "dallarair18,Dallara IR18,6,11700";

            var db = VehicleParser.Parse(text);

            Assert.Equal(2, db.Count);
            Assert.True(db.ContainsKey("mx5 mx52016"));
            Assert.True(db.ContainsKey("dallarair18"));
        }

        // T1.2 — linhas com ';' são ignoradas
        [Fact]
        public void Parse_CommentLines_AreIgnored()
        {
            var text = ";name,alias,gears,rpm\n" +
                       "mx5 mx52016,Global Mazda MX-5 Cup,6,7200";

            var db = VehicleParser.Parse(text);

            Assert.Single(db);
        }

        // T1.3 — linhas em branco são ignoradas
        [Fact]
        public void Parse_BlankLines_AreIgnored()
        {
            var text = "\n" +
                       "mx5 mx52016,Global Mazda MX-5 Cup,6,7200\n" +
                       "\n";

            var db = VehicleParser.Parse(text);

            Assert.Single(db);
        }

        // T1.4 — nome com espaços é a chave exata
        [Fact]
        public void Parse_CarNameWithSpaces_IsKeyedCorrectly()
        {
            var text = "dirtsprint winged 305,Dirt Sprint Car - 305,1,8900";

            var db = VehicleParser.Parse(text);

            Assert.True(db.ContainsKey("dirtsprint winged 305"));
        }

        // T1.5 — Gears e RpmUp são int
        [Fact]
        public void Parse_Fields_AreCorrectlyTyped()
        {
            var text = "mx5 mx52016,Global Mazda MX-5 Cup,6,7200";

            var db = VehicleParser.Parse(text);
            var car = db["mx5 mx52016"];

            Assert.IsType<int>(car.Gears);
            Assert.IsType<int>(car.RpmUp);
            Assert.Equal(6, car.Gears);
            Assert.Equal(7200, car.RpmUp);
        }

        // T1.6 — Gears == 1 parseia sem erro
        [Fact]
        public void Parse_SingleGearCar_ParsesWithoutError()
        {
            var text = "dirtsprint winged 305,Dirt Sprint Car - 305,1,8900";

            var db = VehicleParser.Parse(text);
            var car = db["dirtsprint winged 305"];

            Assert.Equal(1, car.Gears);
        }

        // T1.7 — linha com != 4 campos lança FormatException
        [Fact]
        public void Parse_LineWithWrongFieldCount_ThrowsFormatException()
        {
            var text = "mx5 mx52016,Global Mazda MX-5 Cup,6";

            var ex = Assert.Throws<FormatException>(() => VehicleParser.Parse(text));
            Assert.Contains("mx5 mx52016", ex.Message);
        }

        // T1.8 — RpmUp <= 0 lança ArgumentOutOfRangeException
        [Fact]
        public void Parse_ZeroRpmUp_ThrowsArgumentOutOfRangeException()
        {
            var text = "mx5 mx52016,Global Mazda MX-5 Cup,6,0";

            Assert.Throws<ArgumentOutOfRangeException>(() => VehicleParser.Parse(text));
        }

        // T1.8 — Gears <= 0 lança ArgumentOutOfRangeException
        [Fact]
        public void Parse_ZeroGears_ThrowsArgumentOutOfRangeException()
        {
            var text = "mx5 mx52016,Global Mazda MX-5 Cup,0,7200";

            Assert.Throws<ArgumentOutOfRangeException>(() => VehicleParser.Parse(text));
        }

        // T1.9 — LoadFromFile lê um arquivo real
        [Fact]
        public void LoadFromFile_ValidFile_ReturnsEntries()
        {
            var path = Path.GetTempFileName();
            File.WriteAllText(path, "mx5 mx52016,Global Mazda MX-5 Cup,6,7200\n");

            try
            {
                var db = VehicleParser.LoadFromFile(path);
                Assert.Single(db);
                Assert.True(db.ContainsKey("mx5 mx52016"));
            }
            finally
            {
                File.Delete(path);
            }
        }

        // T1.10 — Lookup retorna null para nome desconhecido
        [Fact]
        public void Lookup_UnknownCarName_ReturnsNull()
        {
            var db = new Dictionary<string, CarSpec>
            {
                ["mx5 mx52016"] = new CarSpec("mx5 mx52016", "Global Mazda MX-5 Cup", 6, 7200)
            };

            var result = VehicleParser.Lookup(db, "carro_inexistente");

            Assert.Null(result);
        }
    }
}
