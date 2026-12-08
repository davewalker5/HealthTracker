using HealthTracker.Entities.Devices;

namespace HealthTracker.Client.Interfaces
{
    public interface IManufacturerClient
    {
        /// <summary>Retrieves a manufacturer by ID.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>The requested manufacturer.</returns>
        Task<Manufacturer> GetAsync(int id);

        /// <summary>Retrieves a page of manufacturers in name order.</summary>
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
        /// <param name="name">The new manufacturer name.</param>
        /// <returns>The updated manufacturer.</returns>
        Task<Manufacturer> UpdateAsync(int id, string name);

        /// <summary>Deletes a manufacturer by ID.</summary>
        /// <param name="id">The manufacturer ID.</param>
        Task DeleteAsync(int id);
    }
}
