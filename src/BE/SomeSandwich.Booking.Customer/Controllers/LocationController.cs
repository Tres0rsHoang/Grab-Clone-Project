using MediatR;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.UseCases.Location.Common.Dtos;
using SomeSandwich.Booking.UseCases.Location.GetDriverLocation;

namespace SomeSandwich.Booking.Customer.Controllers;

/// <summary>
/// Location controller.
/// </summary>
[ApiController]
[Route("api/location")]
[ApiExplorerSettings(GroupName = "location")]
public class LocationController : ControllerBase
{
    private readonly IMediator mediator;


    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator">Mediator instance.</param>
    public LocationController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Get location of driver.
    /// </summary>
    /// <param name="id">Id of driver.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    /// <returns></returns>
    [HttpGet("driver/{id:int}")]
    public async Task<LocationDto> GetDriverLocation(int id, CancellationToken cancellationToken)
    {
        var query = new GetDriverLocationQuery { DriverId = id };

        return await mediator.Send(query, cancellationToken);
    }
}
