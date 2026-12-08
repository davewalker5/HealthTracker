using HealthTracker.Entities.Devices;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Entities.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers
{
    [Authorize]
    [ApiController]
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Route("[controller]")]
    public class ManufacturerController : Controller
    {
        private readonly IHealthTrackerFactory _factory;

        /// <summary>Creates the manufacturer controller.</summary>
        /// <param name="factory">The business logic factory.</param>
        public ManufacturerController(IHealthTrackerFactory factory)
            => _factory = factory;

        /// <summary>Returns a manufacturer by ID.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>The manufacturer or a 404 response.</returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Manufacturer>> GetAsync(int id)
        {
            var manufacturer = await _factory.Manufacturers.GetAsync(id);
            return manufacturer == null
                ? NotFound(new { message = $"Manufacturer with ID {id} does not exist" })
                : manufacturer;
        }

        /// <summary>Returns a page of manufacturers in name order.</summary>
        /// <param name="pageNumber">The one-based page number.</param>
        /// <param name="pageSize">The maximum number of manufacturers to return.</param>
        /// <returns>The requested page or a 400 response.</returns>
        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<List<Manufacturer>>> ListAsync(int pageNumber, int pageSize)
        {
            if (pageNumber < 1 || pageSize < 1)
            {
                return BadRequest(new { message = "Page number and page size must both be positive" });
            }

            return await _factory.Manufacturers.ListAsync(pageNumber, pageSize);
        }

        /// <summary>Creates a manufacturer.</summary>
        /// <param name="template">The manufacturer details.</param>
        /// <returns>The new manufacturer or a 409 response for a duplicate name.</returns>
        [HttpPost]
        public async Task<ActionResult<Manufacturer>> AddAsync([FromBody] Manufacturer template)
        {
            try
            {
                return await _factory.Manufacturers.AddAsync(template.Name);
            }
            catch (ManufacturerConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>Renames an existing manufacturer.</summary>
        /// <param name="template">The manufacturer ID and new name.</param>
        /// <returns>The updated manufacturer, a 404 response, or a 409 response.</returns>
        [HttpPut]
        public async Task<ActionResult<Manufacturer>> UpdateAsync([FromBody] Manufacturer template)
        {
            try
            {
                var manufacturer = await _factory.Manufacturers.UpdateAsync(template.Id, template.Name);
                return manufacturer == null
                    ? NotFound(new { message = $"Manufacturer with ID {template.Id} does not exist" })
                    : manufacturer;
            }
            catch (ManufacturerConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>Deletes a manufacturer with no associated devices.</summary>
        /// <param name="id">The manufacturer ID.</param>
        /// <returns>A 200, 404, or 409 response.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                return await _factory.Manufacturers.DeleteAsync(id)
                    ? Ok()
                    : NotFound(new { message = $"Manufacturer with ID {id} does not exist" });
            }
            catch (ManufacturerConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
