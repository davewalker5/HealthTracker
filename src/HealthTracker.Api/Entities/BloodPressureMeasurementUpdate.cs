using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using HealthTracker.Entities.Measurements;

namespace HealthTracker.Api.Entities
{
    public class BloodPressureMeasurementUpdate : BloodPressureMeasurement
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

        /// <summary>A supplied null clears the pulse. An omitted value preserves it.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "{0} must be >= {1}")]
        public new int? Pulse
        {
            get => base.Pulse;
            set
            {
                base.Pulse = value;
                PulseSpecified = true;
            }
        }

        [JsonIgnore]
        public bool PulseSpecified { get; private set; }
    }
}
