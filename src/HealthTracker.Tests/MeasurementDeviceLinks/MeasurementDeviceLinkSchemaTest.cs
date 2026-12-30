using HealthTracker.Data;
using HealthTracker.Logic.Factory;
using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Identity;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HealthTracker.Tests.MeasurementDeviceLinks
{
    [TestClass]
    public class MeasurementDeviceLinkSchemaTest
    {
        /// <summary>
        /// Verifies that the migration preserves existing readings and enforces optional device links.
        /// </summary>
        [TestMethod]
        public async Task CanApplyAndRollBackMeasurementDeviceLinksAsync()
        {
            const string previousMigration = "20261208150052_MeasurementDevices";
            await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<HealthTrackerDbContext>().UseSqlite(connection).Options;
            await using var context = new HealthTrackerDbContext(options);
            var migrator = context.GetService<IMigrator>();
            await migrator.MigrateAsync(previousMigration);

            var person = new Person { FirstNames = "Test", Surname = "Person", DateOfBirth = new DateTime(1980, 1, 1), Height = 1.75m };
            var manufacturer = new Manufacturer { Name = "Test Manufacturer" };
            var glucoseMeter = new MeasurementDevice { Name = "Glucose Meter", Manufacturer = manufacturer, DeviceType = MeasurementDeviceType.Glucose };
            var pressureMonitor = new MeasurementDevice { Name = "Pressure Monitor", Manufacturer = manufacturer, DeviceType = MeasurementDeviceType.BloodPressure };
            var cholesterolMeter = new MeasurementDevice { Name = "Cholesterol Meter", Manufacturer = manufacturer, DeviceType = MeasurementDeviceType.Cholesterol };
            context.AddRange(person, glucoseMeter, pressureMonitor, cholesterolMeter);
            await context.SaveChangesAsync();

            var date = new DateTime(2026, 1, 1);
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO BLOOD_GLUCOSE (person_id, date, level) VALUES ({person.Id}, {date}, {5.4m})");
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO BLOOD_PRESSURE (person_id, date, systolic, diastolic) VALUES ({person.Id}, {date}, {120}, {80})");
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO CHOLESTEROL (person_id, date, total, hdl, ldl, triglycerides) VALUES ({person.Id}, {date}, {4.7m}, {1.4m}, {2.8m}, {1.1m})");

            await migrator.MigrateAsync();

            var glucose = await context.BloodGlucoseMeasurements.SingleAsync();
            var pressure = await context.BloodPressureMeasurements.SingleAsync();
            var cholesterol = await context.CholesterolMeasurements.SingleAsync();
            Assert.AreEqual(5.4m, glucose.Level);
            Assert.AreEqual(120, pressure.Systolic);
            Assert.AreEqual(80, pressure.Diastolic);
            Assert.IsNull(pressure.Pulse);
            Assert.AreEqual(4.7m, cholesterol.Total);
            Assert.IsNull(glucose.DeviceId);
            Assert.IsNull(pressure.DeviceId);
            Assert.IsNull(cholesterol.DeviceId);

            glucose.DeviceId = glucoseMeter.Id;
            pressure.DeviceId = pressureMonitor.Id;
            pressure.Pulse = 72;
            cholesterol.DeviceId = cholesterolMeter.Id;
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var factory = new HealthTrackerFactory(context, null, null);
            var glucoseResults = await factory.BloodGlucoseMeasurements.ListAsync(reading => reading.Id == glucose.Id, 1, 1);
            var pressureResults = await factory.BloodPressureMeasurements.ListAsync(reading => reading.Id == pressure.Id, 1, 1);
            Assert.AreEqual(glucoseMeter.Name, glucoseResults.Single().Device.Name);
            Assert.AreEqual(pressureMonitor.Name, pressureResults.Single().Device.Name);
            Assert.AreEqual(72, pressureResults.Single().Pulse);
            Assert.AreEqual(cholesterolMeter.Id, (await context.CholesterolMeasurements.Include(reading => reading.Device).SingleAsync()).Device.Id);

            await AssertForeignKeyViolationAsync(
                () => context.Database.ExecuteSqlRawAsync("UPDATE BLOOD_GLUCOSE SET device_id = 2147483647"));
            await AssertForeignKeyViolationAsync(
                () => context.Database.ExecuteSqlRawAsync("UPDATE BLOOD_PRESSURE SET device_id = 2147483647"));
            await AssertForeignKeyViolationAsync(
                () => context.Database.ExecuteSqlRawAsync("UPDATE CHOLESTEROL SET device_id = 2147483647"));
            await AssertForeignKeyViolationAsync(() => context.MeasurementDevices.ExecuteDeleteAsync());

            await migrator.MigrateAsync(previousMigration);
            foreach (var table in new[] { "BLOOD_GLUCOSE", "BLOOD_PRESSURE", "CHOLESTEROL" })
            {
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM pragma_table_info($table) WHERE name = 'device_id'";
                command.Parameters.AddWithValue("$table", table);
                Assert.AreEqual(0L, await command.ExecuteScalarAsync());

                command.CommandText = $"SELECT COUNT(*) FROM {table}";
                command.Parameters.Clear();
                Assert.AreEqual(1L, await command.ExecuteScalarAsync());
            }
            Assert.AreEqual(3, await context.MeasurementDevices.CountAsync());
        }

        /// <summary>
        /// Verifies that a database operation violates a SQLite foreign key constraint.
        /// </summary>
        /// <param name="operation">The database operation.</param>
        private static async Task AssertForeignKeyViolationAsync(Func<Task> operation)
        {
            var exception = await Assert.ThrowsExceptionAsync<SqliteException>(operation);
            Assert.AreEqual(19, exception.SqliteErrorCode);
        }
    }
}
