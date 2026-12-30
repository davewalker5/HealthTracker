using HealthTracker.Entities.Devices;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace HealthTracker.Entities.Measurements
{
    [ExcludeFromCodeCoverage]
    public class BloodPressureMeasurement : MeasurementBase
    {
        public int? DeviceId { get; set; }

#nullable enable annotations
        public MeasurementDevice? Device { get; set; }
#nullable restore annotations

        [DisplayName("Systolic")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} must be >= {1}")]
        public int Systolic { get ; set; }

        [DisplayName("Diastolic")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} must be >= {1}")]
        public int Diastolic { get; set; }

        [Display(Name = "Pulse (bpm)")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} must be >= {1}")]
        public int? Pulse { get; set; }

        [NotMapped]
        public string Assessment { get; set; }
    }
}
