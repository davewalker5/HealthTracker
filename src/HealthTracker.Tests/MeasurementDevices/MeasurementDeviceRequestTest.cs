using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using HealthTracker.Data;
using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;
using HealthTracker.Logic.Factory;

namespace HealthTracker.Tests.MeasurementDevices
{
    [TestClass]
    public class MeasurementDeviceRequestTest
    {
        /// <summary>Verifies that a device can be saved with only its manufacturer ID.</summary>
        [TestMethod]
        public async Task SavesDeviceWithoutManufacturerNavigationAsync()
        {
            using var context = HealthTrackerDbContextFactory.CreateInMemoryDbContext();
            var factory = new HealthTrackerFactory(context, null, null);
            var manufacturer = await factory.Manufacturers.AddAsync("Test Manufacturer");
            var device = new MeasurementDevice
            {
                Name = "Test Meter",
                ManufacturerId = manufacturer.Id,
                DeviceType = MeasurementDeviceType.Glucose
            };
            var request = JsonSerializer.Deserialize<MeasurementDevice>(JsonSerializer.Serialize(device));

            Assert.IsNull(request.Manufacturer);
            Assert.IsTrue(Validator.TryValidateObject(request, new ValidationContext(request), [], validateAllProperties: true));
            var added = await factory.MeasurementDevices.AddAsync(request);
            Assert.AreEqual(manufacturer.Id, added.Manufacturer.Id);
            Assert.AreEqual(MeasurementDeviceType.Glucose, added.DeviceType);
            Assert.IsNull(added.Model);
            Assert.IsNull(added.SerialNumber);

            request.Id = added.Id;
            request.Name = "Renamed Meter";
            var updated = await factory.MeasurementDevices.UpdateAsync(request);
            Assert.AreEqual("Renamed Meter", updated.Name);
            Assert.AreEqual(manufacturer.Id, updated.Manufacturer.Id);
        }

        /// <summary>Verifies that an omitted device type is distinct from explicitly selecting glucose.</summary>
        [TestMethod]
        public void RejectsJsonWithoutDeviceType()
        {
            Assert.ThrowsException<JsonException>(() => JsonSerializer.Deserialize<MeasurementDevice>(
                """{"Name":"Test Meter","ManufacturerId":1}"""));
        }
    }
}
