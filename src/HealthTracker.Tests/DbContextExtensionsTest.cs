using HealthTracker.Data;
using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Identity;

namespace HealthTracker.Tests
{
    [TestClass]
    public class DbContextExtensionsTest
    {
        [TestMethod]
        public void CanGetDbSetForValidEntityTest()
        {
            var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            var dbSet = context.GetDbSet<Person>();
            Assert.IsNotNull(dbSet);
        }

        /// <summary>
        /// Verifies that the manufacturer set can be resolved by entity type.
        /// </summary>
        [TestMethod]
        public void CanGetDbSetForManufacturerTest()
        {
            using var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            Assert.AreSame(context.Manufacturers, context.GetDbSet<Manufacturer>());
        }

        /// <summary>
        /// Verifies that the measurement device set can be resolved by entity type.
        /// </summary>
        [TestMethod]
        public void CanGetDbSetForMeasurementDeviceTest()
        {
            using var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            Assert.AreSame(context.MeasurementDevices, context.GetDbSet<MeasurementDevice>());
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CannotGetDbSetForInvalidEntityTest()
        {
            var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            _ = context.GetDbSet<DbContextExtensionsTest>();
        }
    }
}
