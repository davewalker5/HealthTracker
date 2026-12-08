using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Interfaces;

namespace HealthTracker.DataExchange.Export
{
    internal static class MeasurementDeviceExportLookup
    {
        /// <summary>Loads device details in one query when readings have unresolved device links.</summary>
        /// <param name="factory">The business logic factory.</param>
        /// <param name="hasUnloadedDevices">Whether any devices or their manufacturers need loading.</param>
        /// <returns>The devices indexed by ID, or null when no lookup is needed.</returns>
        internal static async Task<IReadOnlyDictionary<int, MeasurementDevice>> LoadAsync(
            IHealthTrackerFactory factory,
            bool hasUnloadedDevices)
        {
            if (!hasUnloadedDevices)
            {
                return null;
            }

            var devices = await factory.MeasurementDevices.ListAsync(1, int.MaxValue);
            return devices.ToDictionary(device => device.Id);
        }
    }
}
