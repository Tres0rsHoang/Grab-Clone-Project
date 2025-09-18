using MediatR;
using SomeSandwich.Booking.Domain.Order.Enums;

namespace SomeSandwich.Booking.UseCases.Order.SetOrderStatus;

/// <summary>
/// Command for set the status of order.
/// </summary>
public class SetOrderStatusCommand : IRequest
{
    /// <summary>
    ///  Id of the order.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Status to apply to the order.
    /// </summary>
    public OrderStatus OrderStatus { get; set; }
}
