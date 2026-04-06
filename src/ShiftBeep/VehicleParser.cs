#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using ShiftBeep.Models;

namespace ShiftBeep
{
    public static class VehicleParser
    {
        public static Dictionary<string, CarSpec> Parse(string text)
        {
            var db = new Dictionary<string, CarSpec>();
            var lines = text.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith(";"))
                    continue;

                var parts = line.Split(',');
                if (parts.Length != 4)
                    throw new FormatException(
                        $"Line {i + 1}: expected 4 fields, got {parts.Length}: '{line}'");

                var name  = parts[0].Trim();
                var alias = parts[1].Trim();

                if (!int.TryParse(parts[2].Trim(), out int gears))
                    throw new FormatException($"Line {i + 1}: invalid gears value: '{parts[2]}'");

                if (!int.TryParse(parts[3].Trim(), out int rpmUp))
                    throw new FormatException($"Line {i + 1}: invalid rpm value: '{parts[3]}'");

                if (gears <= 0)
                    throw new ArgumentOutOfRangeException(nameof(gears),
                        $"Line {i + 1}: gears must be > 0, got {gears}");

                if (rpmUp <= 0)
                    throw new ArgumentOutOfRangeException(nameof(rpmUp),
                        $"Line {i + 1}: rpm must be > 0, got {rpmUp}");

                db[name] = new CarSpec(name, alias, gears, rpmUp);
            }

            return db;
        }

        public static Dictionary<string, CarSpec> LoadFromFile(string path) =>
            Parse(File.ReadAllText(path));

        public static CarSpec? Lookup(Dictionary<string, CarSpec> db, string carName) =>
            db.TryGetValue(carName, out var car) ? car : null;
    }
}
