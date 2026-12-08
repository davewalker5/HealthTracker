using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Entities.Interfaces;
using HealthTracker.Enumerations.Enumerations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers
{
    [Authorize]
    [ApiController]
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Route("[controller]")]
    public class MeasurementDeviceController : Controller
    {
        private readonly IHealthTrackerFactory _factory;

        /// <summary>Creates the device controller.</summary>
        /// <param name="factory">The business logic factory.</param>
        public MeasurementDeviceController(IHealthTrackerFactory factory)
            => _factory = factory;

        /// <summary>Returns a device by ID.</summary>
        /// <param name="id">The device ID.</param>
        /// <returns>The device or a 404 response.</returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MeasurementDevice>> GetAsync(int id)
        {
            var device = await _factory.MeasurementDevices.GetAsync(id);
            return device == null
                ? NotFound(new { message = $"Measurement device with ID {id} does not exist" })
                : device;
        }

        /// <summary>Returns a filtered page of devices in name order.</summary>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <param name="pageSize">The maximum number of devices to return.</param>
        /// <param name="manufacturerId">The optional manufacturer filter.</param>
        /// <param name="deviceType">The optional device type filter.</param>
        /// <returns>The requested page or a 400 response.</returns>
        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<List<MeasurementDevice>>> ListAsync(
            int pageNumber,
            int pageSize,
            [FromQuery] int? manufacturerId,
            [FromQuery] MeasurementDeviceType? deviceType)
        {
            try
            {
                return await _factory.MeasurementDevices.ListAsync(pageNumber, pageSize, manufacturerId, deviceType);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Creates a device.</summary>
        /// <param name="template">The device details.</param>
        /// <returns>The new device or a 409 response for a duplicate name.</returns>
        [HttpPost]
        public async Task<ActionResult<MeasurementDevice>> AddAsync([FromBody] MeasurementDevice template)
        {
            try
            {
                return await _factory.MeasurementDevices.AddAsync(template);
            }
            catch (MeasurementDeviceConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Updates an existing device.</summary>
        /// <param name="template">The device ID and new details.</param>
        /// <returns>The updated device, a 404 response, or a 409 response.</returns>
        [HttpPut]
        public async Task<ActionResult<MeasurementDevice>> UpdateAsync([FromBody] MeasurementDevice template)
        {
            try
            {
                var device = await _factory.MeasurementDevices.UpdateAsync(template);
                return device == null
                    ? NotFound(new { message = $"Measurement device with ID {template.Id} does not exist" })
                    : device;
            }
            catch (MeasurementDeviceConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Deletes a device with no associated readings.</summary>
        /// <param name="id">The device ID.</param>
        /// <returns>A 200, 404, or 409 response.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                return await _factory.MeasurementDevices.DeleteAsync(id)
                    ? Ok()
                    : NotFound(new { message = $"Measurement device with ID {id} does not exist" });
            }
            catch (MeasurementDeviceConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
