using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MediatR;
using SomeSandwich.Booking.Domain.Order;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.CreateOrder;

/// <summary>
/// This command is used to create an order by an admin.For example, if a customer calls in to place an order, the admin can create the order for them.
/// </summary>
public record CreateOrderByAdminCommand : IRequest<OrderCustomerSummaryDto>
{
    /// <inheritdoc cref="Order.AdminId"/>
    public int? AdminId { get; set; }

    /// <inheritdoc cref="Order.AdminId"/>
    [JsonIgnore]
    public int? CustomerId { get; set; }

    /// <summary>
    /// Phone number of the customer.
    /// </summary>
    [Required]
    required public string PhoneNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Domain.Order.Order.PickupPoint"/>
    [Required]
    [MaxLength(256)]
    required public string PickupPointString { get; set; } = string.Empty;

    /// <inheritdoc cref="Domain.Order.Order.DestinationPoint"/>
    [Required]
    [MaxLength(256)]
    required public string DestinationPointString { get; set; } = string.Empty;

    /// <inheritdoc cref="Order.Price"/>
    [Required]
    required public int Price { get; set; }
}
