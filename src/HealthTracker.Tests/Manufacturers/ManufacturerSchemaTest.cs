using HealthTracker.Data;
using HealthTracker.Entities.Devices;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HealthTracker.Tests.Manufacturers
{
    [TestClass]
    public class ManufacturerSchemaTest
    {
        /// <summary>
        /// Verifies that the manufacturer migration adds and removes the table on SQLite.
        /// </summary>
        [TestMethod]
        public async Task CanApplyAndRollBackManufacturerMigrationAsync()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = CreateContext(connection);
            var migrator = context.GetService<IMigrator>();

            await migrator.MigrateAsync("20260803055809_ExerciseRoute");
            await migrator.MigrateAsync();

            var manufacturer = new Manufacturer { Name = "Test Manufacturer" };
            context.Manufacturers.Add(manufacturer);
            await context.SaveChangesAsync();

            context.Manufacturers.Remove(manufacturer);
            await context.SaveChangesAsync();
            var replacement = new Manufacturer { Name = manufacturer.Name };
            context.Manufacturers.Add(replacement);
            await context.SaveChangesAsync();

            Assert.IsTrue(manufacturer.Id > 0);
            Assert.IsTrue(replacement.Id > manufacturer.Id);
            Assert.AreEqual(replacement.Id, (await context.Manufacturers.AsNoTracking().SingleAsync()).Id);

            await migrator.MigrateAsync("20260803055809_ExerciseRoute");
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'MANUFACTURERS'";
            Assert.AreEqual(0L, await command.ExecuteScalarAsync());
        }

        /// <summary>
        /// Verifies that SQLite rejects missing and duplicate manufacturer names.
        /// </summary>
        /// <param name="name">An invalid name to insert after the initial record.</param>
        [DataTestMethod]
        [DataRow(null)]
        [DataRow("Test Manufacturer")]
        public async Task RejectsInvalidManufacturerNameAsync(string name)
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = CreateContext(connection);
            await context.GetService<IMigrator>().MigrateAsync();

            context.Manufacturers.Add(new Manufacturer { Name = "Test Manufacturer" });
            await context.SaveChangesAsync();

            context.Manufacturers.Add(new Manufacturer { Name = name });
            var exception = await Assert.ThrowsExceptionAsync<DbUpdateException>(() => context.SaveChangesAsync());
            Assert.IsInstanceOfType<SqliteException>(exception.InnerException);
            var sqliteException = (SqliteException)exception.InnerException;
            Assert.AreEqual(name is null ? 1299 : 2067, sqliteException.SqliteExtendedErrorCode);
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
