using HealthTracker.Entities.Devices;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthTracker.Mvc.Models
{
    public class MeasurementDeviceListViewModel : ListViewModelBase<MeasurementDevice>
    {
        public int? ManufacturerId { get; set; }
        public MeasurementDeviceType? DeviceType { get; set; }
        public IEnumerable<SelectListItem> Manufacturers { get; set; } = [];
    }
}
