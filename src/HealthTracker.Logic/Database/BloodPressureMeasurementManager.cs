using HealthTracker.Entities.Interfaces;
using HealthTracker.Entities.Logging;
using HealthTracker.Entities.Measurements;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HealthTracker.Logic.Database
{
    public class BloodPressureMeasurementManager : MeasurementManagerBase, IBloodPressureMeasurementManager
    {
        internal BloodPressureMeasurementManager(IHealthTrackerFactory factory) : base(factory)
        {
        }

        /// <summary>
        /// Return all measurements matching the specified criteria
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BloodPressureMeasurement>> ListAsync(Expression<Func<BloodPressureMeasurement, bool>> predicate, int pageNumber, int pageSize)
            => await Context.BloodPressureMeasurements
                            .Include(reading => reading.Device)
                            .Where(predicate)
                            .OrderBy(x => x.Date)
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync();

        /// <summary>
        /// Add a new measurement from individual measurement components
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="date"></param>
        /// <param name="systolic"></param>
        /// <param name="diastolic"></param>
        /// <param name="deviceId">The optional measurement device ID.</param>
        /// <param name="pulse">The optional pulse in beats per minute.</param>
        /// <returns></returns>
        public async Task<BloodPressureMeasurement> AddAsync(
            int personId, DateTime date, int systolic, int diastolic, int? deviceId = null, int? pulse = null)
        {
            Factory.Logger.LogMessage(Severity.Info, $"Adding blood pressure measurement: Person ID {personId}, {date.ToShortDateString()}, {systolic}/{diastolic}");

            CheckPersonExists(personId);

            var measurement = new BloodPressureMeasurement
            {
                PersonId = personId,
                DeviceId = deviceId,
                Date = date,
                Systolic = systolic,
                Diastolic = diastolic,
                Pulse = pulse
            };

            await Context.BloodPressureMeasurements.AddAsync(measurement);
            await Context.SaveChangesAsync();

            return measurement;
        }

        /// <summary>
        /// Update the properties of the specified measurement
        /// </summary>
        /// <param name="id"></param>
        /// <param name="personId"></param>
        /// <param name="date"></param>
        /// <param name="systolic"></param>
        /// <param name="diastolic"></param>
        /// <returns></returns>
        public Task<BloodPressureMeasurement> UpdateAsync(int id, int personId, DateTime date, int systolic, int diastolic)
            => UpdateAsync(id, personId, date, systolic, diastolic, null, null, updateDevice: false, updatePulse: false);

        /// <summary>Updates a blood pressure measurement and its optional device link.</summary>
        /// <param name="id">The measurement ID.</param>
        /// <param name="personId">The person ID.</param>
        /// <param name="date">The measurement timestamp.</param>
        /// <param name="systolic">The systolic reading.</param>
        /// <param name="diastolic">The diastolic reading.</param>
        /// <param name="deviceId">The device ID, or null to remove the device link.</param>
        /// <returns>The updated measurement.</returns>
        public Task<BloodPressureMeasurement> UpdateAsync(int id, int personId, DateTime date, int systolic, int diastolic, int? deviceId)
            => UpdateAsync(id, personId, date, systolic, diastolic, deviceId, null, updatePulse: false);

        /// <summary>Saves the changes to an existing blood pressure measurement.</summary>
        /// <param name="id">The measurement ID.</param>
        /// <param name="personId">The person ID.</param>
        /// <param name="date">The measurement timestamp.</param>
        /// <param name="systolic">The systolic reading.</param>
        /// <param name="diastolic">The diastolic reading.</param>
        /// <param name="deviceId">The optional device ID.</param>
        /// <param name="pulse">The optional pulse in beats per minute.</param>
        /// <param name="updateDevice">Whether to replace the device link.</param>
        /// <param name="updatePulse">Whether to replace the recorded pulse.</param>
        /// <returns>The updated measurement.</returns>
        public async Task<BloodPressureMeasurement> UpdateAsync(
            int id, int personId, DateTime date, int systolic, int diastolic,
            int? deviceId, int? pulse, bool updateDevice = true, bool updatePulse = true)
        {
            Factory.Logger.LogMessage(Severity.Info, $"Updating blood pressure measurement with ID {id}: Person ID {personId}, {date.ToShortDateString()}, {systolic}/{diastolic}");

            var measurement = Context.BloodPressureMeasurements.FirstOrDefault(x => x.Id == id);
            if (measurement != null)
            {
                CheckPersonExists(personId);

                // Save the changes
                measurement.PersonId = personId;
                measurement.Date = date;
                measurement.Systolic = systolic;
                measurement.Diastolic = diastolic;
                if (updateDevice)
                {
                    measurement.DeviceId = deviceId;
                }
                if (updatePulse)
                {
                    measurement.Pulse = pulse;
                }

                await Context.SaveChangesAsync();
            }

            return measurement;
        }

        /// <summary>
        /// Delete the measurement with the specified Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DeleteAsync(int id)
        {
            Factory.Logger.LogMessage(Severity.Info, $"Deleting blood pressure measurement with ID {id}");

            var measurement = Context.BloodPressureMeasurements.FirstOrDefault(x => x.Id == id);
            if (measurement != null)
            {
                Factory.Context.Remove(measurement);
                await Factory.Context.SaveChangesAsync();
            }
        }
    }
}
