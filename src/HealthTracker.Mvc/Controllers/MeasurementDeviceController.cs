using HealthTracker.Client.Interfaces;
using HealthTracker.Configuration.Interfaces;
using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Enumerations.Enumerations;
using HealthTracker.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthTracker.Mvc.Controllers
{
    [Authorize]
    public class MeasurementDeviceController : Controller
    {
        private readonly IMeasurementDeviceClient _devices;
        private readonly IManufacturerClient _manufacturers;
        private readonly IHealthTrackerApplicationSettings _settings;

        /// <summary>Creates the measurement device maintenance controller.</summary>
        /// <param name="devices">The device API client.</param>
        /// <param name="manufacturers">The manufacturer API client.</param>
        /// <param name="settings">The application settings.</param>
        public MeasurementDeviceController(
            IMeasurementDeviceClient devices,
            IManufacturerClient manufacturers,
            IHealthTrackerApplicationSettings settings)
        {
            _devices = devices;
            _manufacturers = manufacturers;
            _settings = settings;
        }

        /// <summary>Shows the device filters and, after a search, a page of matching devices.</summary>
        /// <param name="search">Whether to load results.</param>
        /// <param name="manufacturerId">The optional manufacturer filter.</param>
        /// <param name="deviceType">The optional device type filter.</param>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <returns>The list page.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(
            bool search = false,
            int? manufacturerId = null,
            MeasurementDeviceType? deviceType = null,
            int pageNumber = 1)
        {
            var model = new MeasurementDeviceListViewModel
            {
                ManufacturerId = manufacturerId,
                DeviceType = deviceType,
                Manufacturers = await GetManufacturerOptionsAsync()
            };

            if (manufacturerId is <= 0 || (deviceType.HasValue && !Enum.IsDefined(deviceType.Value)))
            {
                ModelState.AddModelError(string.Empty, "Select a valid manufacturer and device type.");
            }

            if (search && ModelState.IsValid)
            {
                try
                {
                    var page = Math.Max(1, pageNumber);
                    var pageSize = _settings.ResultsPageSize;
                    var results = await _devices.ListAsync(page, pageSize, manufacturerId, deviceType);
                    model.SetEntities(results, page, pageSize);
                }
                catch (HealthTrackerApiRequestException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(model);
        }

        /// <summary>Opens the editor for a new or existing device.</summary>
        /// <param name="id">The device ID, or zero for a new device.</param>
        /// <returns>The editor or the list with an error message.</returns>
        [HttpGet]
        public async Task<IActionResult> Edit(int id = 0)
        {
            try
            {
                var model = new MeasurementDeviceEditViewModel();
                if (id != 0)
                {
                    var device = await _devices.GetAsync(id);
                    model.Id = device.Id;
                    model.Name = device.Name;
                    model.ManufacturerId = device.ManufacturerId;
                    model.DeviceType = device.DeviceType;
                    model.Model = device.Model;
                    model.SerialNumber = device.SerialNumber;
                }

                model.Manufacturers = await GetManufacturerOptionsAsync();
                return View(model);
            }
            catch (HealthTrackerApiRequestException ex)
            {
                TempData["MeasurementDeviceError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>Saves the device entered in the editor.</summary>
        /// <param name="form">The device details from the form.</param>
        /// <returns>The list on success or the editor with validation errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MeasurementDeviceEditViewModel form)
        {
            if (ModelState.IsValid)
            {
                var device = new MeasurementDevice
                {
                    Id = form.Id,
                    Name = form.Name,
                    ManufacturerId = form.ManufacturerId.Value,
                    DeviceType = form.DeviceType.Value,
                    Model = form.Model,
                    SerialNumber = form.SerialNumber
                };

                try
                {
                    var saved = device.Id == 0
                        ? await _devices.AddAsync(device)
                        : await _devices.UpdateAsync(device);
                    TempData["MeasurementDeviceMessage"] = $"{saved.Name} saved.";
                    return RedirectToAction(nameof(Index), new { search = true });
                }
                catch (HealthTrackerApiRequestException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            form.Manufacturers = await GetManufacturerOptionsAsync();
            return View(form);
        }

        /// <summary>Deletes a device and returns to the filtered list.</summary>
        /// <param name="id">The device ID.</param>
        /// <param name="manufacturerId">The selected manufacturer filter.</param>
        /// <param name="deviceType">The selected device type filter.</param>
        /// <param name="pageNumber">The current page number.</param>
        /// <returns>A redirect back to the list.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int id, int? manufacturerId, MeasurementDeviceType? deviceType, int pageNumber = 1)
        {
            try
            {
                await _devices.DeleteAsync(id);
                TempData["MeasurementDeviceMessage"] = "Measurement device deleted.";
            }
            catch (HealthTrackerApiRequestException ex)
            {
                TempData["MeasurementDeviceError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { search = true, manufacturerId, deviceType, pageNumber });
        }

        /// <summary>Gets the manufacturer options used in filters and the editor.</summary>
        /// <returns>The manufacturers in API order.</returns>
        private async Task<IEnumerable<SelectListItem>> GetManufacturerOptionsAsync()
        {
            var items = await _manufacturers.ListAsync(1, int.MaxValue);
            return new SelectList(items, nameof(Manufacturer.Id), nameof(Manufacturer.Name));
        }
    }
}
