using HealthTracker.Data;
using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HealthTracker.Tests.MeasurementDevices
{
    [TestClass]
    public class MeasurementDeviceSchemaTest
    {
        private const string ManufacturerMigration = "20261208143508_Manufacturers";

        /// <summary>
        /// Verifies that existing manufacturers can be used by devices and survive rollback.
        /// </summary>
        [TestMethod]
        public async Task CanApplyAndRollBackMeasurementDeviceMigrationAsync()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
            await connection.OpenAsync();
            await using var context = CreateContext(connection);
            var migrator = context.GetService<IMigrator>();
            await migrator.MigrateAsync(ManufacturerMigration);

            var manufacturer = new Manufacturer { Name = "Test Manufacturer" };
            context.Manufacturers.Add(manufacturer);
            await context.SaveChangesAsync();

            await migrator.MigrateAsync("20261208150052_MeasurementDevices");
            context.MeasurementDevices.AddRange(
                new MeasurementDevice { Name = "Glucose Meter", ManufacturerId = manufacturer.Id, DeviceType = MeasurementDeviceType.Glucose },
                new MeasurementDevice { Name = "Pressure Monitor", ManufacturerId = manufacturer.Id, DeviceType = MeasurementDeviceType.BloodPressure },
                new MeasurementDevice
                {
                    Name = "Cholesterol Meter",
                    ManufacturerId = manufacturer.Id,
                    DeviceType = MeasurementDeviceType.Cholesterol,
                    Model = "Model A",
                    SerialNumber = "SN123"
                });
            await context.SaveChangesAsync();

            var devices = await context.MeasurementDevices.AsNoTracking()
                .Include(device => device.Manufacturer)
                .OrderBy(device => device.DeviceType)
                .ToListAsync();

            CollectionAssert.AreEqual(Enum.GetValues<MeasurementDeviceType>(), devices.Select(device => device.DeviceType).ToArray());
            Assert.IsTrue(devices.All(device => device.Id > 0 && device.Manufacturer.Name == manufacturer.Name));
            Assert.IsNull(devices[0].Model);
            Assert.IsNull(devices[0].SerialNumber);
            Assert.AreEqual("Model A", devices[2].Model);
            Assert.AreEqual("SN123", devices[2].SerialNumber);

            await Assert.ThrowsExceptionAsync<SqliteException>(() => context.Manufacturers.ExecuteDeleteAsync());

            await migrator.MigrateAsync(ManufacturerMigration);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'MEASUREMENT_DEVICES'";
            Assert.AreEqual(0L, await command.ExecuteScalarAsync());
            Assert.AreEqual(manufacturer.Id, (await context.Manufacturers.AsNoTracking().SingleAsync()).Id);
        }

        /// <summary>
        /// Verifies that SQLite enforces device name and manufacturer constraints.
        /// </summary>
        /// <param name="name">The name to persist.</param>
        /// <param name="useExistingManufacturer">Whether to reference an existing manufacturer.</param>
        /// <param name="expectedErrorCode">The expected SQLite constraint error.</param>
        [DataTestMethod]
        [DataRow(null, true, 1299)]
        [DataRow("Existing Device", true, 2067)]
        [DataRow("Unknown Manufacturer Device", false, 787)]
        public async Task RejectsInvalidDeviceAsync(string name, bool useExistingManufacturer, int expectedErrorCode)
        {
            await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
            await connection.OpenAsync();
            await using var context = CreateContext(connection);
            await context.GetService<IMigrator>().MigrateAsync();

            context.MeasurementDevices.Add(new MeasurementDevice
            {
                Name = "Existing Device",
                Manufacturer = new Manufacturer { Name = "First Manufacturer" }
            });
            var manufacturer = new Manufacturer { Name = "Second Manufacturer" };
            context.Manufacturers.Add(manufacturer);
            await context.SaveChangesAsync();

            context.MeasurementDevices.Add(new MeasurementDevice
            {
                Name = name,
                ManufacturerId = useExistingManufacturer ? manufacturer.Id : int.MaxValue
            });

            var exception = await Assert.ThrowsExceptionAsync<DbUpdateException>(() => context.SaveChangesAsync());
            Assert.IsInstanceOfType<SqliteException>(exception.InnerException);
            Assert.AreEqual(expectedErrorCode, ((SqliteException)exception.InnerException).SqliteExtendedErrorCode);
        }

        /// <summary>
        /// Creates a context backed by the test's SQLite connection.
        /// </summary>
        /// <param name="connection">The open SQLite connection.</param>
        /// <returns>The test context.</returns>
        private static HealthTrackerDbContext CreateContext(SqliteConnection connection)
        {
            var options = new DbContextOptionsBuilder<HealthTrackerDbContext>()
                .UseSqlite(connection)
                .Options;

            return new HealthTrackerDbContext(options);
        }
    }
}
