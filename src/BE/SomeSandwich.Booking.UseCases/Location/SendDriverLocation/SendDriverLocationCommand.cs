using MediatR;

namespace SomeSandwich.Booking.UseCases.Location.SendDriverLocation;

/// <summary>
/// Represents a command for sending a driver's location.
/// </summary>
public class SendDriverLocationCommand : IRequest
{
    /// <summary>
    /// Id of driver.
    /// </summary>
    public int DriverId { get; set; }

    /// <summary>
    /// Longitude coordinate of the driver's location.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Latitude coordinate of the driver's location.
    /// </summary>
    public double Latitude { get; set; }
}
