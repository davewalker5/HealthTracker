#nullable enable

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using HealthTracker.Enumerations.Enumerations;

namespace HealthTracker.Entities.Devices
{
    [ExcludeFromCodeCoverage]
    public sealed class MeasurementDevice : NamedEntity
    {
        public int ManufacturerId { get; set; }

        public Manufacturer? Manufacturer { get; set; }

        [JsonRequired]
        public MeasurementDeviceType DeviceType { get; set; }

        public string? Model { get; set; }

        public string? SerialNumber { get; set; }
    }
}
