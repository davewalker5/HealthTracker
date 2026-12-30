using HealthTracker.Entities.Measurements;
using System.Linq.Expressions;

namespace HealthTracker.Entities.Interfaces
{
    public interface IBloodPressureMeasurementManager
    {
        Task<BloodPressureMeasurement> AddAsync(int personId, DateTime date, int systolic, int diastolic, int? deviceId = null, int? pulse = null);
        Task DeleteAsync(int id);
        Task<List<BloodPressureMeasurement>> ListAsync(Expression<Func<BloodPressureMeasurement, bool>> predicate, int pageNumber, int pageSize);
        Task<BloodPressureMeasurement> UpdateAsync(int id, int personId, DateTime date, int systolic, int diastolic);
        Task<BloodPressureMeasurement> UpdateAsync(int id, int personId, DateTime date, int systolic, int diastolic, int? deviceId);
        Task<BloodPressureMeasurement> UpdateAsync(
            int id, int personId, DateTime date, int systolic, int diastolic,
            int? deviceId, int? pulse, bool updateDevice = true, bool updatePulse = true);
    }
}
