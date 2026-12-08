using HealthTracker.Data;
using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Logic.Factory;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Tests.Manufacturers
{
    [TestClass]
    public class ManufacturerManagerTest
    {
        /// <summary>Verifies manufacturer creation, pagination, updates and deletion through the factory.</summary>
        [TestMethod]
        public async Task ManagesManufacturersAsync()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<HealthTrackerDbContext>().UseSqlite(connection).Options;
            await using var context = new HealthTrackerDbContext(options);
            await context.Database.MigrateAsync();
            var manager = new HealthTrackerFactory(context, null, null).Manufacturers;

            var zeta = await manager.AddAsync(" ZETA ");
            var alpha = await manager.AddAsync("Alpha");
            Assert.AreEqual("ZETA", (await manager.GetAsync(zeta.Id)).Name);
            Assert.AreEqual(alpha.Id, (await manager.ListAsync(1, 1)).Single().Id);
            Assert.AreEqual(zeta.Id, (await manager.ListAsync(2, 1)).Single().Id);
            Assert.AreEqual(0, (await manager.ListAsync(3, 1)).Count);
            await Assert.ThrowsExceptionAsync<ArgumentOutOfRangeException>(() => manager.ListAsync(0, 1));

            await Assert.ThrowsExceptionAsync<ArgumentException>(() => manager.AddAsync(" "));
            await Assert.ThrowsExceptionAsync<ManufacturerConflictException>(() => manager.AddAsync(" Alpha "));
            await Assert.ThrowsExceptionAsync<ManufacturerConflictException>(() => manager.UpdateAsync(zeta.Id, "Alpha"));
            Assert.AreEqual("ZETA", (await manager.UpdateAsync(zeta.Id, "ZETA")).Name);
            Assert.AreEqual("Zeta Devices", (await manager.UpdateAsync(zeta.Id, "Zeta Devices")).Name);

            context.MeasurementDevices.Add(new MeasurementDevice { ManufacturerId = alpha.Id, Name = "Alpha Meter" });
            await context.SaveChangesAsync();
            await Assert.ThrowsExceptionAsync<ManufacturerConflictException>(() => manager.DeleteAsync(alpha.Id));
            Assert.IsNotNull(await manager.GetAsync(alpha.Id));

            Assert.IsTrue(await manager.DeleteAsync(zeta.Id));
            Assert.IsNull(await manager.GetAsync(zeta.Id));
            Assert.IsNull(await manager.UpdateAsync(zeta.Id, "Missing"));
            Assert.IsFalse(await manager.DeleteAsync(zeta.Id));
        }
    }
}
