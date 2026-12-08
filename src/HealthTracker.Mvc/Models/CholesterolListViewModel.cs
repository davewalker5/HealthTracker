using HealthTracker.Entities.Measurements;

namespace HealthTracker.Mvc.Models
{
    public class CholesterolListViewModel : FilteredViewModelBase<CholesterolMeasurement>
    {
        public IEnumerable<CholesterolMeasurement> Measurements => Entities;
    }
}
