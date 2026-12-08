#nullable enable

using HealthTracker.Entities.Devices;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace HealthTracker.Entities.Measurements
{
    [ExcludeFromCodeCoverage]
    public class BloodGlucoseMeasurement : MeasurementBase
    {
        public int? DeviceId { get; set; }

        public MeasurementDevice? Device { get; set; }

        [DisplayName("Level")]
        [Range(1.0, double.MaxValue, ErrorMessage = "{0} must be >= {1}")]
        public decimal Level { get ; set; }
    }
}
