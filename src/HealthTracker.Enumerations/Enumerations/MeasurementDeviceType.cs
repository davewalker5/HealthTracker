using System.ComponentModel.DataAnnotations;

namespace HealthTracker.Enumerations.Enumerations
{
    public enum MeasurementDeviceType
    {
        Glucose = 0,
        [Display(Name = "Blood pressure")]
        BloodPressure = 1,
        Cholesterol = 2
    }
}
