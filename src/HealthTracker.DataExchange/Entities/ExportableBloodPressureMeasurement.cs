using HealthTracker.DataExchange.Attributes;
using System;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;

namespace HealthTracker.DataExchange.Entities
{
    [ExcludeFromCodeCoverage]
    public class ExportableBloodPressureMeasurement : ExportableDeviceMeasurement
    {
        public const string CsvRecordPattern = @"^""[0-9]+""," + QuotedCsvField + @",""[0-9]+-[A-Za-z]+-[0-9]+ [0-9]+:[0-9]+:[0-9]+"",""[0-9]+"",""[0-9]+""," + QuotedCsvField + OptionalDeviceFields;

        [Export("Systolic", 4)]
        public int Systolic { get; set; }

        [Export("Diastolic", 5)]
        public int Diastolic { get; set; }

        [Export("Assessment", 6)]
        public string Assessment { get; set; }

        public static ExportableBloodPressureMeasurement FromCsv(string record)
        {
            var fields = ReadFields(record);
            var measurement = new ExportableBloodPressureMeasurement
            {
                PersonId = int.Parse(fields[0].Trim()),
                Name = fields[1].Trim(),
                Date = DateTime.ParseExact(fields[2].Trim(), TimestampFormat, CultureInfo.CurrentCulture),
                Systolic = int.Parse(fields[3].Trim()),
                Diastolic = int.Parse(fields[4].Trim()),
                Assessment = fields[5].Trim()
            };
            measurement.ReadDeviceFields(fields, 6);
            return measurement;
        }
    }
}
