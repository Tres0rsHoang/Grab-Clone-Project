using MediatR;
using Saritasa.Tools.Common.Pagination;
using SomeSandwich.Booking.Domain.Order.Enums;
using SomeSandwich.Booking.UseCases.Common.Pagination;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.SearchOrder;

/// <summary>
///
/// </summary>
public class SearchOrderQuery : PageQueryFilter, IRequest<PagedList<OrderSummaryDto>>
{
    /// <summary>
    ///
    /// </summary>
    public int? DriverId { get; set; }

    /// <summary>
    ///
    /// </summary>
    public int? CustomerId { get; set; }

    /// <summary>
    /// Order status.
    /// </summary>
    public OrderStatus? OrderStatus { get; set; }
}
