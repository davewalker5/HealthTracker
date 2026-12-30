using HealthTracker.Entities.Interfaces;
using HealthTracker.Entities.Identity;
using HealthTracker.DataExchange.Interfaces;
using ClosedXML.Excel;
using HealthTracker.DataExchange.Entities;

namespace HealthTracker.DataExchange.Import
{
    public class OmronConnectBloodPressureImporter : IOmronConnectBloodPressureImporter
    {
        private readonly string _dateColumnTitle;
        private readonly string _systolicColumnTitle;
        private readonly string _diastolicColumnTitle;
        private readonly string _pulseColumnTitle;
        private readonly IHealthTrackerFactory _factory;
        private readonly IBloodPressureMeasurementImporter _importer;

        public OmronConnectBloodPressureImporter(
            IHealthTrackerFactory factory,
            IBloodPressureMeasurementImporter importer,
            string dateColumnTitle,
            string systolicColumnTitle,
            string diastolicColumnTitle,
            string pulseColumnTitle = "Pulse (bpm)")
        {
            _dateColumnTitle = dateColumnTitle;
            _systolicColumnTitle = systolicColumnTitle;
            _diastolicColumnTitle = diastolicColumnTitle;
            _pulseColumnTitle = pulseColumnTitle;
            _factory = factory;
            _importer = importer;
        }

        /// <summary>
        /// Import an OMRON Connect formatted XLSX file represented by a base 64 encoded string of its content
        /// </summary>
        /// <param name="encoded"></param>
        /// <param name="personId"></param>
        /// <returns></returns>
        public async Task ImportAsync(string encoded, int personId)
            => await ImportAsync(Convert.FromBase64String(encoded), personId);

        /// <summary>
        /// Import an OMRON Connect formatted XLSX file represented by a byte array of its content
        /// </summary>
        /// <param name="content"></param>
        /// <param name="personId"></param>
        /// <returns></returns>
        public async Task ImportAsync(byte[] content, int personId)
        {
            // Retrieve the details of the person
            var people = await _factory.People.ListAsync(x => x.Id == personId, 1, int.MaxValue);
            var person = people.First();

            // Generate CSV format content and import the data
            var records = GenerateCsvContent(content, person);
            await _importer.ImportAsync(records);
        }

        /// <summary>
        /// Generate CSV-format content for all records in the specified content array. That array
        /// contains the content of an XLSX file
        /// </summary>
        /// <param name="content"></param>
        /// <param name="person"></param>
        private IEnumerable<string> GenerateCsvContent(byte[] content, Person person)
        {
            List<string> records = [""];

            using (var stream = new MemoryStream(content))
            {
                using (var workbook = new XLWorkbook(stream))
                {
                    // The data is assumed to be in the first worksheet
                    var worksheet = workbook.Worksheet(1);
                    var headerRow = worksheet.FirstRowUsed();

                    // Get the indices of the columns of interest
                    var columns = headerRow.CellsUsed().ToDictionary(cell => cell.Address.ColumnNumber, cell => cell.GetString());
                    var dateColumn = FindColumn(columns, _dateColumnTitle);
                    var systolicColumn = FindColumn(columns, _systolicColumnTitle);
                    var diastolicColumn = FindColumn(columns, _diastolicColumnTitle);
                    var pulseColumn = FindColumn(columns, _pulseColumnTitle);
                    if (dateColumn == null || systolicColumn == null || diastolicColumn == null)
                    {
                        throw new FormatException("The spreadsheet must contain date, systolic and diastolic columns");
                    }

                    var deviceColumns = new[] { "Manufacturer", "Device Name", "Device Model", "Serial Number" }
                        .Select(title => FindColumn(columns, title))
                        .ToArray();

                    // Extract the CSV-formatted data
                    foreach (IXLRow row in worksheet.RowsUsed().Skip(1)) 
                    {
                        var date = ExtractMeasurementDate(row.Cell(dateColumn.Value).Value.ToString());
                        var systolic = row.Cell(systolicColumn.Value).GetString();
                        var diastolic = row.Cell(diastolicColumn.Value).GetString();
                        var pulse = pulseColumn.HasValue ? row.Cell(pulseColumn.Value).GetString() : "";
                        string[] fields = [person.Id.ToString(), person.Name, date.ToString(ExportableEntityBase.TimestampFormat),
                            systolic, diastolic, "", .. deviceColumns.Select(column => column.HasValue ? row.Cell(column.Value).GetString() : ""), pulse];
                        var record = string.Join(",", fields.Select(field => $"\"{field.Replace("\"", "\"\"")}\""));
                        records.Add(record);
                    } 
                }
            }

            return records;
        }

        /// <summary>Finds the actual worksheet column for a header.</summary>
        /// <param name="columns">Header names by column number.</param>
        /// <param name="title">The header to locate.</param>
        /// <returns>The one-based column number, or null if absent.</returns>
        private static int? FindColumn(Dictionary<int, string> columns, string title)
            => columns.Where(column => column.Value == title).Select(column => (int?)column.Key).FirstOrDefault();

        /// <summary>
        /// Extract the measurement date from the date column
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        private static DateTime ExtractMeasurementDate(string date)
        {
            DateTime extracted;

            // Remove the time and trim the result
            var dateString = date.Split(' ')[0].Trim();

            try
            {
                // Attempt conversion without modification
                extracted = DateTime.Parse(dateString);
            }
            catch (FormatException)
            {
                // Assume the day and month are the wrong way round: Swap them and try again
                var words = dateString.Split('/');
                dateString = $"{words[1]}/{words[0]}/{words[2]}";
                extracted = DateTime.Parse(dateString);
            }

            return extracted;
        }
    }
}
