using HealthTracker.Api.Entities;
using HealthTracker.Enumerations.Enumerations;
using HealthTracker.Entities.Interfaces;
using HealthTracker.Entities.Measurements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace HealthTracker.Api.Controllers
{
    [Authorize]
    [ApiController]
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Route("[controller]")]
    public class BloodGlucoseMeasurementController : Controller
    {
        private const string DateTimeFormat = "yyyy-MM-dd H:mm:ss";

        private readonly IHealthTrackerFactory _factory;

        public BloodGlucoseMeasurementController(IHealthTrackerFactory factory)
            => _factory = factory;

        /// <summary>
        /// Return a single measurement given its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<BloodGlucoseMeasurement>> Get(int id)
        {
            var measurements = await _factory.BloodGlucoseMeasurements.ListAsync(x => x.Id == id, 1, int.MaxValue);
            return measurements.First();
        }

        /// <summary>
        /// Return a list of all measurements for a person
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("{personId}/{from}/{to}/{pageNumber}/{pageSize}")]
        public async Task<ActionResult<IEnumerable<BloodGlucoseMeasurement>>> ListBloodGlucoseMeasurementsForPersonAsync(int personId, string from, string to, int pageNumber, int pageSize)
        {
            // Decode the start and end date and convert them to dates
            DateTime fromDate = DateTime.ParseExact(HttpUtility.UrlDecode(from), DateTimeFormat, null);
            DateTime toDate = DateTime.ParseExact(HttpUtility.UrlDecode(to), DateTimeFormat, null);

            // Retrieve matching results
            var measurements = await _factory.BloodGlucoseMeasurements.ListAsync(
                x => (x.PersonId == personId) && (x.Date >= fromDate) && (x.Date <= toDate),
                pageNumber,
                pageSize);

            if (measurements == null)
            {
                return NoContent();
            }

            return measurements;
        }

        /// <summary>
        /// Add a measurement from a template contained in the request body
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        public async Task<ActionResult<BloodGlucoseMeasurement>> AddBloodGlucoseMeasurementAsync([FromBody] BloodGlucoseMeasurement template)
        {
            if (!await IsGlucoseDeviceAsync(template.DeviceId))
            {
                return BadRequest(new { message = "Select a registered glucose measurement device." });
            }

            // Add the measurement
            var measurement = await _factory.BloodGlucoseMeasurements.AddAsync(
                template.PersonId,
                template.Date,
                template.Level,
                template.DeviceId
            );

            return measurement;
        }

        /// <summary>
        /// Update a measurement from a template contained in the request body
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        public async Task<ActionResult<BloodGlucoseMeasurement>> UpdateBloodGlucoseMeasurementAsync([FromBody] BloodGlucoseMeasurementUpdate template)
        {
            if (template.DeviceIdSpecified && !await IsGlucoseDeviceAsync(template.DeviceId))
            {
                return BadRequest(new { message = "Select a registered glucose measurement device." });
            }

            if (template.DeviceIdSpecified)
            {
                return await _factory.BloodGlucoseMeasurements.UpdateAsync(
                    template.Id, template.PersonId, template.Date, template.Level, template.DeviceId);
            }

            return await _factory.BloodGlucoseMeasurements.UpdateAsync(
                template.Id, template.PersonId, template.Date, template.Level);
        }

        /// <summary>Checks that the optional device is registered as a glucose device.</summary>
        /// <param name="deviceId">The optional device ID.</param>
        /// <returns>Whether the device selection is valid.</returns>
        private async Task<bool> IsGlucoseDeviceAsync(int? deviceId)
            => deviceId == null ||
               (await _factory.MeasurementDevices.GetAsync(deviceId.Value))?.DeviceType == MeasurementDeviceType.Glucose;

        /// <summary>
        /// Delete a measurement
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBloodGlucoseMeasurements(int id)
        {
            // Check the measurement exists, first
            var measurements = await _factory.BloodGlucoseMeasurements.ListAsync(x => x.Id == id, 1, int.MaxValue);
            if (!measurements.Any())
            {
                return NotFound();
            }

            // It does, so delete it
            await _factory.BloodGlucoseMeasurements.DeleteAsync(id);
            return Ok();
        }
    }
}
