using MediatR;

namespace SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;

/// <summary>
/// Command to book a driver for a ride request.
/// </summary>
public class BookingDriverCommand : IRequest<int>
{
    /// <summary>
    /// OrderId to booking driver.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the passenger making the booking.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the longitude coordinate of the pickup location.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Gets or sets the latitude coordinate of the pickup location.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Gets or sets the type of car requested by the passenger.
    /// </summary>
    public string CarType { get; set; } = string.Empty;
}
