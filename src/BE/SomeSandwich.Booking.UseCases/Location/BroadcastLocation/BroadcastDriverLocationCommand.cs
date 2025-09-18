using MediatR;

namespace SomeSandwich.Booking.UseCases.Location.BroadcastLocation;

/// <summary>
///
/// </summary>
public class BroadcastDriverLocationCommand : IRequest
{
    public int DriverId { get; set; }

    /// <summary>
    ///
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    ///
    /// </summary>
    public double Longitude { get; set; }
}
