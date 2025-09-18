using MediatR;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.SendOrder;

/// <summary>
/// Command for sending an order.
/// </summary>
public class SendOrderToDriverCommand : IRequest
{
    /// <summary>
    /// Id of the order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Fcm token of user associated with the driver.
    /// </summary>
    public string DriverToken { get; set; } = string.Empty;

    /// <summary>
    /// Name of the customer.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the customer.
    /// </summary>
    public string CustomerPhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Pickup point geolocation information.
    /// </summary>
    public GeolocationDto PickupPoint { get; set; } = new();

    /// <summary>
    /// Destination point geolocation information.
    /// </summary>
    public GeolocationDto DestinationPoint { get; set; } = new();

    /// <summary>
    /// Time that order is created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Price of the order.
    /// </summary>
    public int Price { get; set; }
}
