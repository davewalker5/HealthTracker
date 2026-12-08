using HealthTracker.Client.Interfaces;
using HealthTracker.Configuration.Interfaces;
using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.Extensions.Logging;

namespace HealthTracker.Client.ApiClient
{
    public sealed class MeasurementDeviceClient : HealthTrackerClientBase, IMeasurementDeviceClient
    {
        private const string RouteKey = "MeasurementDevice";
        private string DeviceRoute => Settings.ApiRoutes.First(route => route.Name == RouteKey).Route;

        /// <summary>Creates the measurement device API client.</summary>
        /// <param name="client">The HTTP transport.</param>
        /// <param name="settings">The API settings.</param>
        /// <param name="tokenProvider">The authentication token provider.</param>
        /// <param name="logger">The client logger.</param>
        public MeasurementDeviceClient(
            IHealthTrackerHttpClient client,
            IHealthTrackerApplicationSettings settings,
            IAuthenticationTokenProvider tokenProvider,
            ILogger<MeasurementDeviceClient> logger)
            : base(client, settings, tokenProvider, logger)
        {
        }

        /// <inheritdoc />
        public async Task<MeasurementDevice> GetAsync(int id)
            => Deserialize<MeasurementDevice>(await SendDirectAsync($"{DeviceRoute}/{id}", null, HttpMethod.Get));

        /// <inheritdoc />
        public async Task<List<MeasurementDevice>> ListAsync(
            int pageNumber,
            int pageSize,
            int? manufacturerId = null,
            MeasurementDeviceType? deviceType = null)
        {
            var filters = new List<string>();
            if (manufacturerId is { } id)
            {
                filters.Add($"manufacturerId={id}");
            }
            if (deviceType is { } type)
            {
                if (!Enum.IsDefined(type))
                {
                    throw new ArgumentOutOfRangeException(nameof(deviceType), "Select a supported device type");
                }
                filters.Add($"deviceType={(int)type}");
            }

            var route = $"{DeviceRoute}/{pageNumber}/{pageSize}";
            if (filters.Count > 0)
            {
                route += $"?{string.Join("&", filters)}";
            }

            var json = await SendDirectAsync(route, null, HttpMethod.Get);
            return Deserialize<List<MeasurementDevice>>(json);
        }

        /// <inheritdoc />
        public async Task<MeasurementDevice> AddAsync(MeasurementDevice details)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(details.Name, nameof(details.Name));
            var json = await SendIndirectAsync(RouteKey, Serialize(details), HttpMethod.Post);
            return Deserialize<MeasurementDevice>(json);
        }

        /// <inheritdoc />
        public async Task<MeasurementDevice> UpdateAsync(MeasurementDevice details)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(details.Name, nameof(details.Name));
            var json = await SendIndirectAsync(RouteKey, Serialize(details), HttpMethod.Put);
            return Deserialize<MeasurementDevice>(json);
        }

        /// <inheritdoc />
        public async Task DeleteAsync(int id)
            => await SendDirectAsync($"{DeviceRoute}/{id}", null, HttpMethod.Delete);
    }
}
