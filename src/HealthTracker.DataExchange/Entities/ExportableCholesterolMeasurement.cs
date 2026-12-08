using HealthTracker.DataExchange.Attributes;
using System;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;
using DocumentFormat.OpenXml.InkML;

namespace HealthTracker.DataExchange.Entities
{
    [ExcludeFromCodeCoverage]
    public class ExportableCholesterolMeasurement : ExportableDeviceMeasurement
    {
        public const string CsvRecordPattern = @"^""[0-9]+""," + QuotedCsvField + @",""[0-9]+-[A-Za-z]+-[0-9]+ [0-9]+:[0-9]+:[0-9]+"",""[0-9.]+"",""[0-9.]+"",""[0-9.]+"",""[0-9.]+""" + OptionalDeviceFields;

        [Export("Total", 4)]
        public decimal Total { get; set; }

        [Export("HDL", 5)]
        public decimal HDL { get; set; }

        [Export("LDL", 6)]
        public decimal LDL { get; set; }

        [Export("Triglycerides", 7)]
        public decimal Triglycerides { get; set; }

        public static ExportableCholesterolMeasurement FromCsv(string record)
        {
            var fields = ReadFields(record);
            var measurement = new ExportableCholesterolMeasurement
            {
                PersonId = int.Parse(fields[0].Trim()),
                Name = fields[1].Trim(),
                Date = DateTime.ParseExact(fields[2].Trim(), TimestampFormat, CultureInfo.CurrentCulture),
                Total = decimal.Parse(fields[3].Trim()),
                HDL = decimal.Parse(fields[4].Trim()),
                LDL = decimal.Parse(fields[5].Trim()),
                Triglycerides = decimal.Parse(fields[6].Trim())
            };
            measurement.ReadDeviceFields(fields, 7);
            return measurement;
        }
    }
}
