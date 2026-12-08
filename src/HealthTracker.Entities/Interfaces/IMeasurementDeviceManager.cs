#nullable enable

using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;

namespace HealthTracker.Entities.Interfaces
{
    public interface IMeasurementDeviceManager
    {
        /// <summary>Finds a measurement device and its manufacturer.</summary>
        /// <param name="id">The device ID.</param>
        /// <returns>The device, or null if it does not exist.</returns>
        Task<MeasurementDevice?> GetAsync(int id);

        /// <summary>Lists measurement devices in name order.</summary>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <param name="pageSize">The maximum number of devices to return.</param>
        /// <param name="manufacturerId">The optional manufacturer filter.</param>
        /// <param name="deviceType">The optional device type filter.</param>
        /// <returns>The requested page.</returns>
        Task<List<MeasurementDevice>> ListAsync(
            int pageNumber,
            int pageSize,
            int? manufacturerId = null,
            MeasurementDeviceType? deviceType = null);

        /// <summary>Registers a measurement device.</summary>
        /// <param name="details">The device details.</param>
        /// <returns>The registered device.</returns>
        Task<MeasurementDevice> AddAsync(MeasurementDevice details);

        /// <summary>Updates a registered measurement device.</summary>
        /// <param name="details">The device ID and new details.</param>
        /// <returns>The updated device, or null if it does not exist.</returns>
        Task<MeasurementDevice?> UpdateAsync(MeasurementDevice details);

        /// <summary>Deletes a device with no associated readings.</summary>
        /// <param name="id">The device ID.</param>
        /// <returns>Whether a device was deleted.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
