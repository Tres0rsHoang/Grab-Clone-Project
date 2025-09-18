using MediatR;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.GetOrderById;

/// <summary>
/// Query to retrieve an order by id.
/// </summary>
public class GetOrderByIdQuery : IRequest<OrderSummaryDto>
{
    /// <summary>
    /// Id of order.
    /// </summary>
    public int Id { get; set; }
}
