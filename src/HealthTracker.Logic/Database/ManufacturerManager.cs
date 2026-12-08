#nullable enable

using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Entities.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Logic.Database
{
    internal sealed class ManufacturerManager : DatabaseManagerBase, IManufacturerManager
    {
        private const int SqliteUniqueConstraint = 2067;
        private const int SqliteForeignKeyConstraint = 787;
        private const int SqliteTriggerConstraint = 1811;

        /// <summary>Creates the manufacturer manager for the factory's database context.</summary>
        /// <param name="factory">The business logic factory.</param>
        internal ManufacturerManager(IHealthTrackerFactory factory) : base(factory)
        {
        }

        /// <inheritdoc />
        public Task<Manufacturer?> GetAsync(int id)
            => Context.Manufacturers.FirstOrDefaultAsync(manufacturer => manufacturer.Id == id);

        /// <inheritdoc />
        public async Task<List<Manufacturer>> ListAsync(int pageNumber, int pageSize)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

            var offset = (pageNumber - 1L) * pageSize;
            if (offset > int.MaxValue)
            {
                return [];
            }

            return await Context.Manufacturers
                .OrderBy(manufacturer => manufacturer.Name)
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Manufacturer> AddAsync(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            name = name.Trim();
            await EnsureUniqueNameAsync(name, null);

            var manufacturer = new Manufacturer { Name = name };
            var entry = Context.Manufacturers.Add(manufacturer);
            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraint })
            {
                entry.State = EntityState.Detached;
                throw new ManufacturerConflictException($"Manufacturer '{name}' already exists", ex);
            }

            return manufacturer;
        }

        /// <inheritdoc />
        public async Task<Manufacturer?> UpdateAsync(int id, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            var manufacturer = await GetAsync(id);
            if (manufacturer == null)
            {
                return null;
            }

            name = name.Trim();
            await EnsureUniqueNameAsync(name, id);
            var previousName = manufacturer.Name;
            manufacturer.Name = name;
            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraint })
            {
                manufacturer.Name = previousName;
                Context.Entry(manufacturer).Property(item => item.Name).IsModified = false;
                throw new ManufacturerConflictException($"Manufacturer '{name}' already exists", ex);
            }

            return manufacturer;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
        {
            var manufacturer = await GetAsync(id);
            if (manufacturer == null)
            {
                return false;
            }

            var message = $"Manufacturer '{manufacturer.Name}' has associated devices and cannot be deleted";
            if (await Context.MeasurementDevices.AnyAsync(device => device.ManufacturerId == id))
            {
                throw new ManufacturerConflictException(message);
            }

            var entry = Context.Manufacturers.Remove(manufacturer);
            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException
                { SqliteExtendedErrorCode: SqliteForeignKeyConstraint or SqliteTriggerConstraint })
            {
                entry.State = EntityState.Unchanged;
                throw new ManufacturerConflictException(message, ex);
            }

            return true;
        }

        /// <summary>Checks whether another manufacturer already has the name.</summary>
        /// <param name="name">The proposed name.</param>
        /// <param name="id">The manufacturer to exclude from the check when editing.</param>
        private async Task EnsureUniqueNameAsync(string name, int? id)
        {
            if (await Context.Manufacturers.AnyAsync(manufacturer => manufacturer.Name == name && manufacturer.Id != id))
            {
                throw new ManufacturerConflictException($"Manufacturer '{name}' already exists");
            }
        }
    }
}
