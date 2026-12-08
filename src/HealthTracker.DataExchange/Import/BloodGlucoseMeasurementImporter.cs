using HealthTracker.Entities.Interfaces;
using HealthTracker.DataExchange.Entities;
using HealthTracker.DataExchange.Interfaces;

namespace HealthTracker.DataExchange.Import
{
    public sealed class BloodGlucoseMeasurementImporter : DeviceMeasurementImporter<ExportableBloodGlucoseMeasurement>, IBloodGlucoseMeasurementImporter
    {
        public BloodGlucoseMeasurementImporter(IHealthTrackerFactory factory, string format) : base (factory, format) {}

        /// <summary>
        /// Inflate a record to an object
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        protected override ExportableBloodGlucoseMeasurement Inflate(string record)
            => ExportableBloodGlucoseMeasurement.FromCsv(record);

        /// <summary>
        /// Validate an inflated record
        /// </summary>
        /// <param name="measurement"></param>
        /// <param name="recordCount"></param>
        /// <returns></returns>
        protected override void Validate(ExportableBloodGlucoseMeasurement measurement, int recordCount)
        {
            ValidateCommonFields(measurement, recordCount);
            ValidateDevice(measurement, recordCount);
            ValidateField<decimal>(x => x >= 0M, measurement.Level, "Level", recordCount);
        }

        /// <summary>
        /// Store an inflated record in the database
        /// </summary>
        /// <param name="measurement"></param>
        /// <returns></returns>
        protected override async Task AddAsync(ExportableBloodGlucoseMeasurement measurement)
            => await _factory.BloodGlucoseMeasurements.AddAsync(
                measurement.PersonId,
                measurement.Date,
                measurement.Level,
                GetDeviceId(measurement));
    }
}
