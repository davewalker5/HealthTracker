using HealthTracker.Client.Interfaces;
using HealthTracker.Configuration.Interfaces;
using HealthTracker.Entities.Devices;
using Microsoft.Extensions.Logging;

namespace HealthTracker.Client.ApiClient
{
    public sealed class ManufacturerClient : HealthTrackerClientBase, IManufacturerClient
    {
        private const string RouteKey = "Manufacturer";
        private string ManufacturerRoute => Settings.ApiRoutes.First(route => route.Name == RouteKey).Route;

        /// <summary>Creates the manufacturer API client.</summary>
        /// <param name="client">The HTTP transport.</param>
        /// <param name="settings">The API settings.</param>
        /// <param name="tokenProvider">The authentication token provider.</param>
        /// <param name="logger">The client logger.</param>
        public ManufacturerClient(
            IHealthTrackerHttpClient client,
            IHealthTrackerApplicationSettings settings,
            IAuthenticationTokenProvider tokenProvider,
            ILogger<ManufacturerClient> logger)
            : base(client, settings, tokenProvider, logger)
        {
        }

        /// <inheritdoc />
        public async Task<Manufacturer> GetAsync(int id)
            => Deserialize<Manufacturer>(await SendDirectAsync($"{ManufacturerRoute}/{id}", null, HttpMethod.Get));

        /// <inheritdoc />
        public async Task<List<Manufacturer>> ListAsync(int pageNumber, int pageSize)
        {
            var json = await SendDirectAsync($"{ManufacturerRoute}/{pageNumber}/{pageSize}", null, HttpMethod.Get);
            return Deserialize<List<Manufacturer>>(json);
        }

        /// <inheritdoc />
        public async Task<Manufacturer> AddAsync(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            var json = await SendIndirectAsync(RouteKey, Serialize(new { Name = name }), HttpMethod.Post);
            return Deserialize<Manufacturer>(json);
        }

        /// <inheritdoc />
        public async Task<Manufacturer> UpdateAsync(int id, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            var json = await SendIndirectAsync(RouteKey, Serialize(new { Id = id, Name = name }), HttpMethod.Put);
            return Deserialize<Manufacturer>(json);
        }

        /// <inheritdoc />
        public async Task DeleteAsync(int id)
            => await SendDirectAsync($"{ManufacturerRoute}/{id}", null, HttpMethod.Delete);
    }
}
