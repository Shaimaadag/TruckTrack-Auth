
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZonesController : ControllerBase
    {
        private readonly IZoneService _zoneService;

        public ZonesController(IZoneService zoneService)
        {
            _zoneService = zoneService;
        }

        // Retrieves all zones using pagination.
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var zones = await _zoneService.GetAllAsync(page, pageSize);
            return Ok(zones);
        }

        // Retrieves a zone by its ID.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var zone = await _zoneService.GetByIdAsync(id);
            return Ok(zone);
        }

        // Creates a new zone.
        [HttpPost]
        public async Task<IActionResult> Create(CreateZoneDto dto)
        {
            var zone = await _zoneService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = zone.Id },
                zone
            );
        }

        // Updates an existing zone.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateZoneDto dto)
        {
            await _zoneService.UpdateAsync(id, dto);
            return NoContent();
        }

        // Deletes an existing zone.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _zoneService.DeleteAsync(id);
            return NoContent();
        }
    }
}
