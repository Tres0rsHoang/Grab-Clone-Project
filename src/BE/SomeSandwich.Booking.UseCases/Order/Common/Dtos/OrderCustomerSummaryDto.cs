using SomeSandwich.Booking.Domain.Order;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.UseCases.Order.Common.Dtos;

/// <summary>
/// Order for customer summary DTO.
/// </summary>
public class OrderCustomerSummaryDto
{
    /// <inheritdoc cref="Order.Id"/>
    public int Id { get; set; }

    /// <inheritdoc cref="Domain.Order.Order.CustomerId"/>
    public int? CustomerId { get; set; }

    /// <summary>
    /// Name of the customer.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the customer.
    /// </summary>
    public string CustomerPhoneNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Domain.Order.Order.DriverId"/>
    public int DriverId { get; set; }

    /// <summary>
    /// Name of the driver.
    /// </summary>
    public string DriverName { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarModel"/>
    public string CarModel { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarNumber"/>
    public string CarNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarColor"/>
    public string CarColor { get; set; } = string.Empty;

    /// <inheritdoc cref="Domain.Order.Order.AdminId"/>
    public int AdminId { get; set; }

    /// <inheritdoc cref="Domain.Order.Order.PickupPoint"/>
    public GeolocationDto PickupPoint { get; set; } = new();

    /// <inheritdoc cref="Domain.Order.Order.DestinationPoint"/>
    public GeolocationDto DestinationPoint { get; set; } = new();

    /// <inheritdoc cref="Domain.Order.Order.Price"/>
    public int Price { get; set; }

    /// <inheritdoc cref="Domain.Order.Order.CreatedAt"/>
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc cref="Domain.Order.Order.Comment"/>
    public string Comment { get; set; } = string.Empty;

    /// <inheritdoc cref="Domain.Order.Order.Rating"/>
    public int? Rating { get; set; }

    /// <inheritdoc cref="Domain.Order.Order.ReviewedAt"/>
    public DateTime? ReviewedAt { get; set; }

    /// <inheritdoc cref="Order.PhoneNumber"/>
    public string PhoneNumber { get; set; } = string.Empty;
}
