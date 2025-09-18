using MediatR;
using SomeSandwich.Booking.UseCases.Location.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Location.GetDriverLocation;

/// <summary>
/// Query to get location of driver.
/// </summary>
public class GetDriverLocationQuery : IRequest<LocationDto>
{
    /// <summary>
    /// Id of driver.
    /// </summary>
    public int DriverId { get; set; }
}
