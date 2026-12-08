using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;
using HealthTracker.Data;
using HealthTracker.DataExchange.Entities;
using HealthTracker.DataExchange.Exceptions;
using HealthTracker.DataExchange.Extensions;
using HealthTracker.DataExchange.Import;
using HealthTracker.DataExchange.Interfaces;
using HealthTracker.Entities.Identity;
using HealthTracker.Entities.Interfaces;
using HealthTracker.Logic.Factory;
using HealthTracker.Tests.Mocks;
using Moq;

namespace HealthTracker.Tests.BloodGlucose
{
    [TestClass]
    public class BloodGlucoseMeasurementImportTest
    {
        private IHealthTrackerFactory _factory;
        private IBloodGlucoseMeasurementImporter _importer;
        private Person _person;
        private ExportableBloodGlucoseMeasurement _measurement;
        private string _filePath;

        [TestInitialize]
        public async Task Initialise()
        {
            _person = DataGenerator.RandomPerson(16, 90);
            _measurement = DataGenerator.RandomBloodGlucoseMeasurement(_person.Id, 2024).ToExportable([_person]);

            var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            await context.People.AddAsync(_person);
            await context.SaveChangesAsync();

            var logger = new Mock<IHealthTrackerLogger>();
            _factory = new HealthTrackerFactory(context, null, logger.Object);
            _importer = new BloodGlucoseMeasurementImporter(_factory, ExportableBloodGlucoseMeasurement.CsvRecordPattern);
        }

        [TestCleanup]
        public void CleanUp()
        {
            if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        [TestMethod]
        public void ConvertSingleObjectFromExportable()
        {
            var measurement = _measurement.FromExportable();
            Assert.AreEqual(_measurement.PersonId, measurement.PersonId);
            Assert.AreEqual(_measurement.Date, measurement.Date);
            Assert.AreEqual(_measurement.Level, measurement.Level);
        }

        [TestMethod]
        public void ConvertCollectionFromExportable()
        {
            List<ExportableBloodGlucoseMeasurement> exportable = [_measurement];
            var measurements = exportable.FromExportable();
            Assert.AreEqual(_measurement.PersonId, measurements.First().PersonId);
            Assert.AreEqual(_measurement.Date, measurements.First().Date);
            Assert.AreEqual(_measurement.Level, measurements.First().Level);
        }

        [TestMethod]
        public async Task ImportMeasurementsTest()
        {
            var record = $@"""{_person.Id}"",""{_person.FirstNames} {_person.Surname}"",""{_measurement.Date:dd-MMM-yyyy HH:mm:ss}"",""{_measurement.Level}""";
            _filePath = DataGenerator.TemporaryCsvFilePath();
            File.WriteAllLines(_filePath, ["", record]);

            await _importer.ImportAsync(_filePath);

            var info = new FileInfo(_filePath);
            Assert.AreEqual(info.FullName, _filePath);
            Assert.IsTrue(info.Length > 0);

            var measurements = await _factory.BloodGlucoseMeasurements.ListAsync(x => true, 1, int.MaxValue);
            Assert.AreEqual(1, measurements.Count);
            Assert.AreEqual(_measurement.PersonId, measurements.First().PersonId);
            Assert.AreEqual(_measurement.Date, measurements.First().Date);
            Assert.AreEqual(_measurement.Level, measurements.First().Level);
        }

        /// <summary>Verifies that both device fields are matched without regard to case.</summary>
        [TestMethod]
        public async Task MatchesDeviceNamesCaseInsensitivelyAsync()
        {
            var device = await RegisterDeviceAsync("Acme, Ltd", "Glucose Meter");
            var record = $"\"{_person.Id}\",\"{_person.Name}\",\"{_measurement.Date:dd-MMM-yyyy HH:mm:ss}\",\"5\",\"ACME, LTD\",\"glucose meter\"";

            await _importer.ImportAsync(["Header", record]);

            var measurements = await _factory.BloodGlucoseMeasurements.ListAsync(x => true, 1, 10);
            Assert.AreEqual(device.Id, measurements.Single().DeviceId);
        }

        /// <summary>Verifies that an ambiguous device later in the file prevents any readings from being imported.</summary>
        [TestMethod]
        public async Task RejectsAmbiguousDeviceBeforeSavingReadingsAsync()
        {
            await RegisterDeviceAsync("Acme", "Glucose Meter");
            await RegisterDeviceAsync("ACME", "GLUCOSE METER");
            var record = $"\"{_person.Id}\",\"{_person.Name}\",\"{_measurement.Date:dd-MMM-yyyy HH:mm:ss}\",\"5\"";
            var ambiguous = record + ",\"ACME\",\"GLUCOSE METER\"";

            var error = await Assert.ThrowsExceptionAsync<InvalidFieldValueException>(
                () => _importer.ImportAsync(["Header", record, ambiguous]));

            StringAssert.Contains(error.Message, "Multiple devices match");
            Assert.AreEqual(0, (await _factory.BloodGlucoseMeasurements.ListAsync(x => true, 1, 10)).Count);
        }

        /// <summary>Registers a glucose meter for the import tests.</summary>
        /// <param name="manufacturerName">The manufacturer name.</param>
        /// <param name="deviceName">The device name.</param>
        /// <returns>The registered meter.</returns>
        private async Task<MeasurementDevice> RegisterDeviceAsync(string manufacturerName, string deviceName)
        {
            var manufacturer = await _factory.Manufacturers.AddAsync(manufacturerName);
            return await _factory.MeasurementDevices.AddAsync(new MeasurementDevice
            {
                Name = deviceName,
                ManufacturerId = manufacturer.Id,
                DeviceType = MeasurementDeviceType.Glucose
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidRecordFormatException))]
        public async Task InvalidRecordFormatTest()
        {
            _filePath = DataGenerator.TemporaryCsvFilePath();
            File.WriteAllLines(_filePath, ["", "Invalid record format"]);

            await _importer.ImportAsync(_filePath);
        }
    }
}
