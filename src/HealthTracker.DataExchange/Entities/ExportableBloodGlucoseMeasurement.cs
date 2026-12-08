using HealthTracker.DataExchange.Attributes;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;

namespace HealthTracker.DataExchange.Entities
{
    [ExcludeFromCodeCoverage]
    public class ExportableBloodGlucoseMeasurement : ExportableDeviceMeasurement
    {
        public const string CsvRecordPattern = @"^""[0-9]+""," + QuotedCsvField + @",""[0-9]+-[A-Za-z]+-[0-9]+ [0-9]+:[0-9]+:[0-9]+"",""[0-9\.]+""" + OptionalDeviceFields;

        [Export("Level", 4)]
        public decimal Level { get; set; }

        public static ExportableBloodGlucoseMeasurement FromCsv(string record)
        {
            var fields = ReadFields(record);
            var measurement = new ExportableBloodGlucoseMeasurement
            {
                PersonId = int.Parse(fields[0].Trim()),
                Name = fields[1].Trim(),
                Date = DateTime.ParseExact(fields[2].Trim(), TimestampFormat, CultureInfo.CurrentCulture),
                Level = decimal.Parse(fields[3].Trim())
            };
            measurement.ReadDeviceFields(fields, 4);
            return measurement;
        }
    }
}
