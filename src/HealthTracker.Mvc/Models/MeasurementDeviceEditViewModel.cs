using System.ComponentModel.DataAnnotations;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthTracker.Mvc.Models
{
    public class MeasurementDeviceEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must provide a name")]
        public string Name { get; set; }

        [Display(Name = "Manufacturer")]
        [Required(ErrorMessage = "You must select a manufacturer")]
        [Range(1, int.MaxValue, ErrorMessage = "You must select a manufacturer")]
        public int? ManufacturerId { get; set; }

        [Display(Name = "Device type")]
        [Required(ErrorMessage = "You must select a device type")]
        [EnumDataType(typeof(MeasurementDeviceType), ErrorMessage = "You must select a valid device type")]
        public MeasurementDeviceType? DeviceType { get; set; }

        public string Model { get; set; }

        [Display(Name = "Serial number")]
        public string SerialNumber { get; set; }

        [BindNever]
        public IEnumerable<SelectListItem> Manufacturers { get; set; } = [];
    }
}
