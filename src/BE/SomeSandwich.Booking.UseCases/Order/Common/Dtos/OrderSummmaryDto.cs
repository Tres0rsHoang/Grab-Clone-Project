using SomeSandwich.Booking.Domain.Order;

namespace SomeSandwich.Booking.UseCases.Order.Common.Dtos;

/// <summary>
/// Order summary DTO.
/// </summary>
public class OrderSummaryDto
{
    /// <inheritdoc cref="Order.Id"/>
    public int Id { get; set; }

    /// <inheritdoc cref="Order.CustomerId"/>
    public int CustomerId { get; set; }

    /// <summary>
    /// Name of the customer.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the customer.
    /// </summary>
    public string CustomerPhoneNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Order.DriverId"/>
    public int DriverId { get; set; }

    /// <inheritdoc cref="Order.AdminId"/>
    public int AdminId { get; set; }

    /// <inheritdoc cref="Order.PickupPoint"/>
    public GeolocationDto PickupPoint { get; set; } = new();

    /// <inheritdoc cref="Order.DestinationPoint"/>
    public GeolocationDto DestinationPoint { get; set; } = new();

    /// <inheritdoc cref="Order.Price"/>
    public int Price { get; set; }

    /// <inheritdoc cref="Order.CreatedAt"/>
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc cref="Order.Comment"/>
    public string Comment { get; set; } = string.Empty;

    /// <inheritdoc cref="Order.Rating"/>
    public int? Rating { get; set; }

    /// <inheritdoc cref="Order.ReviewedAt"/>
    public DateTime? ReviewedAt { get; set; }

    /// <inheritdoc cref="Order.PhoneNumber"/>
    public string PhoneNumber { get; set; } = string.Empty;
}
