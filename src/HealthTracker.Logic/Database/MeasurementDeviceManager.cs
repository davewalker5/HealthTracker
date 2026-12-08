#nullable enable

using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Entities.Interfaces;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Logic.Database
{
    internal sealed class MeasurementDeviceManager : DatabaseManagerBase, IMeasurementDeviceManager
    {
        private const int SqliteUniqueConstraint = 2067;
        private const int SqliteForeignKeyConstraint = 787;
        private const int SqliteTriggerConstraint = 1811;

        /// <summary>Creates the device manager for the factory's database context.</summary>
        /// <param name="factory">The business logic factory.</param>
        internal MeasurementDeviceManager(IHealthTrackerFactory factory) : base(factory)
        {
        }

        /// <inheritdoc />
        public Task<MeasurementDevice?> GetAsync(int id)
            => Context.MeasurementDevices.Include(device => device.Manufacturer)
                .FirstOrDefaultAsync(device => device.Id == id);

        /// <inheritdoc />
        public async Task<List<MeasurementDevice>> ListAsync(
            int pageNumber,
            int pageSize,
            int? manufacturerId = null,
            MeasurementDeviceType? deviceType = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
            if (manufacturerId is <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(manufacturerId), "Manufacturer ID must be positive");
            }
            if (deviceType is { } type && !Enum.IsDefined(type))
            {
                throw new ArgumentOutOfRangeException(nameof(deviceType), "Select a supported device type");
            }

            var offset = (pageNumber - 1L) * pageSize;
            if (offset > int.MaxValue)
            {
                return [];
            }

            return await Context.MeasurementDevices
                .Include(device => device.Manufacturer)
                .Where(device => (!manufacturerId.HasValue || device.ManufacturerId == manufacturerId)
                              && (!deviceType.HasValue || device.DeviceType == deviceType))
                .OrderBy(device => device.Name)
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<MeasurementDevice> AddAsync(MeasurementDevice details)
        {
            var device = new MeasurementDevice();
            await SetDetailsAsync(device, details);
            Context.MeasurementDevices.Add(device);
            await SaveDeviceAsync(device);
            return device;
        }

        /// <inheritdoc />
        public async Task<MeasurementDevice?> UpdateAsync(MeasurementDevice details)
        {
            var device = await GetAsync(details.Id);
            if (device == null)
            {
                return null;
            }

            await SetDetailsAsync(device, details);
            await SaveDeviceAsync(device);
            return device;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
        {
            var device = await GetAsync(id);
            if (device == null)
            {
                return false;
            }

            var message = $"Measurement device '{device.Name}' has associated readings and cannot be deleted";
            if (await Context.BloodGlucoseMeasurements.AnyAsync(reading => reading.DeviceId == id) ||
                await Context.BloodPressureMeasurements.AnyAsync(reading => reading.DeviceId == id) ||
                await Context.CholesterolMeasurements.AnyAsync(reading => reading.DeviceId == id))
            {
                throw new MeasurementDeviceConflictException(message);
            }

            var entry = Context.MeasurementDevices.Remove(device);
            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException
                { SqliteExtendedErrorCode: SqliteForeignKeyConstraint or SqliteTriggerConstraint })
            {
                entry.State = EntityState.Unchanged;
                throw new MeasurementDeviceConflictException(message, ex);
            }

            return true;
        }

        /// <summary>Validates and applies device details before saving.</summary>
        /// <param name="device">The device to populate.</param>
        /// <param name="details">The requested details.</param>
        private async Task SetDetailsAsync(MeasurementDevice device, MeasurementDevice details)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(details.Name, nameof(details.Name));
            if (!Enum.IsDefined(details.DeviceType))
            {
                throw new ArgumentException("Select a supported device type", nameof(details.DeviceType));
            }

            var manufacturer = await Factory.Manufacturers.GetAsync(details.ManufacturerId);
            if (manufacturer == null)
            {
                throw new ArgumentException($"Manufacturer with ID {details.ManufacturerId} does not exist", nameof(details.ManufacturerId));
            }

            var name = details.Name.Trim();
            if (await Context.MeasurementDevices.AnyAsync(item => item.Name == name && item.Id != device.Id))
            {
                throw new MeasurementDeviceConflictException($"Measurement device '{name}' already exists");
            }

            device.Name = name;
            device.ManufacturerId = manufacturer.Id;
            device.Manufacturer = manufacturer;
            device.DeviceType = details.DeviceType;
            device.Model = NormalizeOptionalValue(details.Model);
            device.SerialNumber = NormalizeOptionalValue(details.SerialNumber);
        }

        /// <summary>Saves validated details and translates constraint failures from concurrent changes.</summary>
        /// <param name="device">The device being saved.</param>
        private async Task SaveDeviceAsync(MeasurementDevice device)
        {
            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException
                { SqliteExtendedErrorCode: SqliteUniqueConstraint or SqliteForeignKeyConstraint } sqlite)
            {
                var message = sqlite.SqliteExtendedErrorCode == SqliteUniqueConstraint
                    ? $"Measurement device '{device.Name}' already exists"
                    : $"Manufacturer with ID {device.ManufacturerId} no longer exists";
                var entry = Context.Entry(device);
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else
                {
                    await entry.ReloadAsync();
                }

                throw new MeasurementDeviceConflictException(message, ex);
            }
        }

        /// <summary>Trims optional text and stores blank values as null.</summary>
        /// <param name="value">The supplied value.</param>
        /// <returns>The normalised value.</returns>
        private static string? NormalizeOptionalValue(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
