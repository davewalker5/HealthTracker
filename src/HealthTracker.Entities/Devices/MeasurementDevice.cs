#nullable enable

using System.Diagnostics.CodeAnalysis;
using HealthTracker.Enumerations.Enumerations;

namespace HealthTracker.Entities.Devices
{
    [ExcludeFromCodeCoverage]
    public sealed class MeasurementDevice : NamedEntity
    {
        public int ManufacturerId { get; set; }

        public Manufacturer Manufacturer { get; set; } = null!;

        public MeasurementDeviceType DeviceType { get; set; }

        public string? Model { get; set; }

        public string? SerialNumber { get; set; }
    }
}
