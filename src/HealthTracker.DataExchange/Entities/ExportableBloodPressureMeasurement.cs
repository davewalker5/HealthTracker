using HealthTracker.DataExchange.Attributes;
using System;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;

namespace HealthTracker.DataExchange.Entities
{
    [ExcludeFromCodeCoverage]
    public class ExportableBloodPressureMeasurement : ExportableDeviceMeasurement
    {
        public const string CsvRecordPattern = @"^""[0-9]+""," + QuotedCsvField + @",""[0-9]+-[A-Za-z]+-[0-9]+ [0-9]+:[0-9]+:[0-9]+"",""[0-9]+"",""[0-9]+""," + QuotedCsvField + "(?:," + QuotedCsvField + @"){0,5}\r?$";

        [Export("Systolic", 4)]
        public int Systolic { get; set; }

        [Export("Diastolic", 5)]
        public int Diastolic { get; set; }

        [Export("Assessment", 6)]
        public string Assessment { get; set; }

        [Export("Pulse", 12)]
        public int? Pulse { get; set; }

        /// <summary>Reads a blood pressure record with optional device fields and pulse.</summary>
        /// <param name="record">The CSV record.</param>
        /// <returns>The decoded reading.</returns>
        public static ExportableBloodPressureMeasurement FromCsv(string record)
        {
            var fields = ReadFields(record);
            var pulseField = fields.ElementAtOrDefault(10)?.Trim();
            int? pulse = null;
            if (!string.IsNullOrEmpty(pulseField))
            {
                if (!int.TryParse(pulseField, out var parsedPulse))
                {
                    throw new FormatException($"Invalid integer for Pulse: '{pulseField}'");
                }

                pulse = parsedPulse;
            }

            var measurement = new ExportableBloodPressureMeasurement
            {
                PersonId = int.Parse(fields[0].Trim()),
                Name = fields[1].Trim(),
                Date = DateTime.ParseExact(fields[2].Trim(), TimestampFormat, CultureInfo.CurrentCulture),
                Systolic = int.Parse(fields[3].Trim()),
                Diastolic = int.Parse(fields[4].Trim()),
                Assessment = fields[5].Trim(),
                Pulse = pulse
            };
            measurement.ReadDeviceFields(fields, 6);
            return measurement;
        }
    }
}
