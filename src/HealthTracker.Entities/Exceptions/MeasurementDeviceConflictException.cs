namespace HealthTracker.Entities.Exceptions
{
    public sealed class MeasurementDeviceConflictException : Exception
    {
        /// <summary>Creates a measurement device conflict exception.</summary>
        public MeasurementDeviceConflictException()
        {
        }

        /// <summary>Creates a measurement device conflict exception with details.</summary>
        /// <param name="message">The conflict details.</param>
        public MeasurementDeviceConflictException(string message) : base(message)
        {
        }

        /// <summary>Creates a measurement device conflict exception from a database error.</summary>
        /// <param name="message">The conflict details.</param>
        /// <param name="innerException">The underlying error.</param>
        public MeasurementDeviceConflictException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
