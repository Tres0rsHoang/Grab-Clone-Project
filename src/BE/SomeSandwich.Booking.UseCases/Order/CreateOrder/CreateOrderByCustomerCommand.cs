using System.ComponentModel.DataAnnotations;
using MediatR;
using SomeSandwich.Booking.Domain.Order;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.CreateOrder;

/// <summary>
/// Create order command.
/// </summary>
public record CreateOrderByCustomerCommand : IRequest<OrderCustomerSummaryDto>
{
    // /// <inheritdoc cref="Order.CustomerId"/>
    // [Required]
    // required public int CustomerId { get; set; }
    //
    // /// <inheritdoc cref="Order.DriverId"/>
    // [Required]
    // required public int DriverId { get; set; }

    // /// <inheritdoc cref="Order.AdminId"/>
    // public int AdminId { get; set; }

    /// <inheritdoc cref="Order.PickupPoint"/>
    [Required]
    [MaxLength(256)]
    required public string PickupPointString { get; set; } = string.Empty;

    /// <inheritdoc cref="Order.DestinationPoint"/>
    [Required]
    [MaxLength(256)]
    required public string DestinationPointString { get; set; } = string.Empty;

    /// <inheritdoc cref="Order.Price"/>
    [Required]
    required public int Price { get; set; }
}
