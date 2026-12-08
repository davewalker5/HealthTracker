using HealthTracker.DataExchange.Attributes;
using Microsoft.VisualBasic.FileIO;

namespace HealthTracker.DataExchange.Entities
{
    public abstract class ExportableDeviceMeasurement : ExportableMeasurementBase
    {
        protected const string QuotedCsvField = @"""(?:[^""]|"""")*""";
        protected const string OptionalDeviceFields = "(?:," + QuotedCsvField + @"){0,4}\r?$";

        [Export("Manufacturer", 8)]
        public string Manufacturer { get; set; }

        [Export("Device Name", 9)]
        public string DeviceName { get; set; }

        [Export("Device Model", 10)]
        public string DeviceModel { get; set; }

        [Export("Serial Number", 11)]
        public string SerialNumber { get; set; }

        /// <summary>Parses a CSV record, preserving quoted commas and escaped quotes.</summary>
        /// <param name="record">The serialized record.</param>
        /// <returns>The decoded fields.</returns>
        protected static string[] ReadFields(string record)
        {
            using var parser = new TextFieldParser(new StringReader(record)) { TrimWhiteSpace = false };
            parser.SetDelimiters(",");
            return parser.ReadFields();
        }

        /// <summary>Reads the optional device fields appended to the measurement columns.</summary>
        /// <param name="fields">The parsed record fields.</param>
        /// <param name="offset">The index of the first device column.</param>
        protected void ReadDeviceFields(string[] fields, int offset)
        {
            Manufacturer = fields.ElementAtOrDefault(offset);
            DeviceName = fields.ElementAtOrDefault(offset + 1);
            DeviceModel = fields.ElementAtOrDefault(offset + 2);
            SerialNumber = fields.ElementAtOrDefault(offset + 3);
        }
    }
}
