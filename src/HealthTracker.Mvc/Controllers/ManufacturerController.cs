using HealthTracker.Client.Interfaces;
using HealthTracker.Configuration.Interfaces;
using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers
{
    [Authorize]
    public class ManufacturerController : Controller
    {
        private readonly IManufacturerClient _client;
        private readonly IHealthTrackerApplicationSettings _settings;

        /// <summary>Creates the manufacturer maintenance controller.</summary>
        /// <param name="client">The manufacturer API client.</param>
        /// <param name="settings">The application settings.</param>
        public ManufacturerController(IManufacturerClient client, IHealthTrackerApplicationSettings settings)
        {
            _client = client;
            _settings = settings;
        }

        /// <summary>Shows a page of manufacturers without requiring a search.</summary>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <returns>The manufacturer list.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            pageNumber = Math.Max(1, pageNumber);
            var pageSize = _settings.ResultsPageSize;
            var manufacturers = await _client.ListAsync(pageNumber, pageSize);
            var model = new ListViewModelBase<Manufacturer>();
            model.SetEntities(manufacturers, pageNumber, pageSize);
            return View(model);
        }

        /// <summary>Opens the editor for a new or existing manufacturer.</summary>
        /// <param name="id">The manufacturer ID, or zero for a new manufacturer.</param>
        /// <returns>The editor or the list with an error message.</returns>
        [HttpGet]
        public async Task<IActionResult> Edit(int id = 0)
        {
            if (id == 0)
            {
                return View(new Manufacturer());
            }

            try
            {
                return View(await _client.GetAsync(id));
            }
            catch (HealthTrackerApiRequestException ex)
            {
                TempData["ManufacturerError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>Saves the manufacturer entered in the editor.</summary>
        /// <param name="manufacturer">The manufacturer ID and name.</param>
        /// <returns>The list on success, or the editor with validation errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Name")] Manufacturer manufacturer)
        {
            if (!ModelState.IsValid)
            {
                return View(manufacturer);
            }

            try
            {
                var saved = manufacturer.Id == 0
                    ? await _client.AddAsync(manufacturer.Name)
                    : await _client.UpdateAsync(manufacturer.Id, manufacturer.Name);
                TempData["ManufacturerMessage"] = $"{saved.Name} saved.";
                return RedirectToAction(nameof(Index));
            }
            catch (HealthTrackerApiRequestException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(manufacturer);
            }
        }

        /// <summary>Deletes a manufacturer and returns to the list.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>A redirect to the manufacturer list.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _client.DeleteAsync(id);
                TempData["ManufacturerMessage"] = "Manufacturer deleted.";
            }
            catch (HealthTrackerApiRequestException ex)
            {
                TempData["ManufacturerError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
