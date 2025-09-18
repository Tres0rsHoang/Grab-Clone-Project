using System.ComponentModel.DataAnnotations;
using MediatR;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.AssignDriverToOrder;

/// <summary>
/// Assign driver to order command.
/// </summary>
public class AssignDriverToOrderCommand : IRequest<OrderCustomerSummaryDto>
{
    /// <summary>
    /// Order id.
    /// </summary>
    [Required]
    required public int OrderId { get; set; }
}
