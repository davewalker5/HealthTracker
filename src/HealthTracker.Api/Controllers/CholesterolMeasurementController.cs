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
    public class CholesterolMeasurementController : Controller
    {
        private const string DateTimeFormat = "yyyy-MM-dd H:mm:ss";

        private readonly IHealthTrackerFactory _factory;

        public CholesterolMeasurementController(IHealthTrackerFactory factory)
            => _factory = factory;

        /// <summary>
        /// Return a single measurement given its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CholesterolMeasurement>> Get(int id)
        {
            var measurements = await _factory.CholesterolMeasurements.ListAsync(x => x.Id == id, 1, int.MaxValue);
            return measurements.First();
        }

        /// <summary>
        /// Return a list of all cholesterol measurements for a person
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("{personId}/{from}/{to}/{pageNumber}/{pageSize}")]
        public async Task<ActionResult<IEnumerable<CholesterolMeasurement>>> ListCholesterolMeasurementsForPersonAsync(int personId, string from, string to, int pageNumber, int pageSize)
        {
            // Decode the start and end date and convert them to dates
            DateTime fromDate = DateTime.ParseExact(HttpUtility.UrlDecode(from), DateTimeFormat, null);
            DateTime toDate = DateTime.ParseExact(HttpUtility.UrlDecode(to), DateTimeFormat, null);

            // Retrieve matching results
            var measurements = await _factory.CholesterolMeasurements.ListAsync(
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
        /// Add a cholesterol measurement from a template contained in the request body
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        public async Task<ActionResult<CholesterolMeasurement>> AddCholesterolMeasurementAsync([FromBody] CholesterolMeasurement template)
        {
            if (!await IsCholesterolDeviceAsync(template.DeviceId))
            {
                return BadRequest(new { message = "Select a registered cholesterol measurement device." });
            }

            var measurement = await _factory.CholesterolMeasurements.AddAsync(
                template.PersonId,
                template.Date,
                template.Total,
                template.HDL,
                template.LDL,
                template.Triglycerides,
                template.DeviceId
            );
            return measurement;
        }

        /// <summary>
        /// Update a cholesterol measurement from a template contained in the request body
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        public async Task<ActionResult<CholesterolMeasurement>> UpdatePersonAsync([FromBody] CholesterolMeasurementUpdate template)
        {
            if (template.DeviceIdSpecified && !await IsCholesterolDeviceAsync(template.DeviceId))
            {
                return BadRequest(new { message = "Select a registered cholesterol measurement device." });
            }

            var measurement = template.DeviceIdSpecified
                ? await _factory.CholesterolMeasurements.UpdateAsync(
                    template.Id, template.PersonId, template.Date, template.Total, template.HDL, template.LDL, template.Triglycerides, template.DeviceId)
                : await _factory.CholesterolMeasurements.UpdateAsync(
                    template.Id, template.PersonId, template.Date, template.Total, template.HDL, template.LDL, template.Triglycerides);

            if (measurement == null)
            {
                return NotFound(new { message = $"Blood pressure measurement with ID {template.Id} does not exist." });
            }

            return measurement;
        }

        /// <summary>Checks that the optional device is registered as a cholesterol device.</summary>
        /// <param name="deviceId">The optional device ID.</param>
        /// <returns>Whether the device selection is valid.</returns>
        private async Task<bool> IsCholesterolDeviceAsync(int? deviceId)
            => deviceId == null ||
               (await _factory.MeasurementDevices.GetAsync(deviceId.Value))?.DeviceType == MeasurementDeviceType.Cholesterol;

        /// <summary>
        /// Delete a cholesterol measurement
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCholesterolMeasurements(int id)
        {
            // Check the measurement exists, first
            var measurements = await _factory.CholesterolMeasurements.ListAsync(x => x.Id == id, 1, int.MaxValue);
            if (!measurements.Any())
            {
                return NotFound();
            }

            // It does, so delete it
            await _factory.CholesterolMeasurements.DeleteAsync(id);
            return Ok();
        }
    }
}
