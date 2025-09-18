using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.UseCases.Location.BroadcastLocation;
using StackExchange.Redis;

namespace SomeSandwich.Booking.Driver.Controllers;

/// <summary>
/// Location controller.
/// </summary>
[Authorize]
[ApiController]
[Route("api/location")]
[ApiExplorerSettings(GroupName = "location")]
public class LocationController : ControllerBase
{
    private readonly IDatabase cache;
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator">Mediator instance.</param>
    public LocationController(IMediator mediator, IDatabase cache)
    {
        this.mediator = mediator;
        this.cache = cache;
    }

    /// <summary>
    /// Receive driver location.
    /// </summary>
    /// <param name="command">The command containing the driver's current location.</param>
    /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
    /// <returns></returns>
    [HttpPost("current")]
    public async Task<ActionResult> SendDriverCurrentLocation([FromBody] BroadcastDriverLocationCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);

        return Ok();
    }

    // [HttpGet]
    // public async Task<ActionResult> GetAllGeolocation(CancellationToken cancellationToken)
    // {
    //     var member = cache.SortedSetRangeByRank("DriverLocation");
    //
    //     var locations = await cache.GeoPositionAsync("DriverLocation", member);
    //
    //     return Ok(locations);
    // }
    //
    // [HttpGet("distance")]
    // public async Task<ActionResult> GetDistance()
    // {
    //     var drivers = await cache.GeoRadiusAsync("DriverLocation", 106.71700602398585, 10.808709683784828, 10,
    //         GeoUnit.Kilometers);
    //
    //     return Ok(drivers);
    // }
}
