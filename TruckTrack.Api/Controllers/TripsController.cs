
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs;
using TruckTrack.Infra.Service;

namespace TruckTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController(ITripService service) : ControllerBase
{
    // Create a new trip
    [HttpPost]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<ActionResult<TripResponseDto>> Create(
        [FromBody] CreateTripRequest request)
    {
        var trip = await service.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = trip.Id },
            trip);
    }

    // Assign a trip to a driver and truck
    [HttpPut("{id:int}/assign")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<ActionResult<TripResponseDto>> Assign(
        int id,
        [FromBody] AssignTripRequest request)
    {
        return Ok(await service.AssignAsync(id, request));
    }

    // Get trip details
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Dispatcher,Driver")]
    public async Task<ActionResult<TripResponseDto>> GetById(int id)
    {
        var trip = await service.GetByIdAsync(id);

        if (User.IsInRole("Driver"))
        {
            var idClaim = User.FindFirst("sub")?.Value;

            if (!int.TryParse(idClaim, out var driverId))
                return Unauthorized();

            // Drivers can only view their assigned trips
            if (trip.DriverId != driverId)
                return NotFound();
        }

        return Ok(trip);
    }



    // ------------------------------------------------------------
    // FR: Get trip GPS route
    // ------------------------------------------------------------
    [HttpGet("{id:int}/route")]
    [ProducesResponseType(typeof(List<TripRoutePointDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<TripRoutePointDto>>> GetRoute(int id)
    {
        var route = await service.GetRouteAsync(id);
        return Ok(route);
    }


    // ------------------------------------------------------------
    // FR-23: Public trip tracking
    [HttpGet("track/{token}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PublicTrackingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicTrackingDto>> GetPublicTracking(
        string token)
    {
        var tracking = await service.GetPublicTrackingAsync(token);

        return Ok(tracking);
    }


    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] TripListQuery query)
    => Ok(await service.GetListAsync(query));


    [HttpPut("{id:int}/dispatch")]
    public async Task<IActionResult> Dispatch(int id)
        => Ok(await service.DispatchAsync(id));

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelTripRequest request)
        => Ok(await service.CancelAsync(id, request));

    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
        => Ok(await service.CompleteAsync(id));


    [HttpGet("my")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> GetMyTrips([FromQuery] TripListQuery query)
    {
        var idClaim = User.FindFirst("sub")?.Value;

        if (!int.TryParse(idClaim, out var driverId))
            return Unauthorized();

        // يفرض رحلات هالسائق، حتى لو العميل بعت driverId ثاني
        query.DriverId = driverId;

        return Ok(await service.GetListAsync(query));
    }
}