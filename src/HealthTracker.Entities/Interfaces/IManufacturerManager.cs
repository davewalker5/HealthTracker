#nullable enable

using HealthTracker.Entities.Devices;

namespace HealthTracker.Entities.Interfaces
{
    public interface IManufacturerManager
    {
        /// <summary>Finds a manufacturer by ID.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>The manufacturer, or null if it does not exist.</returns>
        Task<Manufacturer?> GetAsync(int id);

        /// <summary>Lists manufacturers in name order.</summary>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <param name="pageSize">The maximum number of manufacturers to return.</param>
        /// <returns>The requested page.</returns>
        Task<List<Manufacturer>> ListAsync(int pageNumber, int pageSize);

        /// <summary>Creates a manufacturer.</summary>
        /// <param name="name">The manufacturer name.</param>
        /// <returns>The new manufacturer.</returns>
        Task<Manufacturer> AddAsync(string name);

        /// <summary>Renames a manufacturer.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <param name="name">The new name.</param>
        /// <returns>The updated manufacturer, or null if it does not exist.</returns>
        Task<Manufacturer?> UpdateAsync(int id, string name);

        /// <summary>Deletes a manufacturer with no associated devices.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>Whether a manufacturer was deleted.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
