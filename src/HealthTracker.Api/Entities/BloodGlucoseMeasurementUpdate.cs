using System.Text.Json.Serialization;
using HealthTracker.Entities.Measurements;

namespace HealthTracker.Api.Entities
{
    public class BloodGlucoseMeasurementUpdate : BloodGlucoseMeasurement
    {
        /// <summary>A supplied null removes the link. An omitted value preserves it.</summary>
        public new int? DeviceId
        {
            get => base.DeviceId;
            set
            {
                base.DeviceId = value;
                DeviceIdSpecified = true;
            }
        }

        [JsonIgnore]
        public bool DeviceIdSpecified { get; private set; }
    }
}
