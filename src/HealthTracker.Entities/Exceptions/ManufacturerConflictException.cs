namespace HealthTracker.Entities.Exceptions
{
    public sealed class ManufacturerConflictException : Exception
    {
        /// <summary>Creates a manufacturer conflict exception.</summary>
        public ManufacturerConflictException()
        {
        }

        /// <summary>Creates a manufacturer conflict exception with details.</summary>
        /// <param name="message">The conflict details.</param>
        public ManufacturerConflictException(string message) : base(message)
        {
        }

        /// <summary>Creates a manufacturer conflict exception from a database error.</summary>
        /// <param name="message">The conflict details.</param>
        /// <param name="innerException">The underlying error.</param>
        public ManufacturerConflictException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
