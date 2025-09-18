using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.Domain.Order.Enums;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;
using SomeSandwich.Booking.UseCases.Order.CreateOrder;
using SomeSandwich.Booking.UseCases.Order.SetOrderStatus;
using SomeSandwich.Booking.UseCases.Users.GetUserByPhoneNumber;

namespace SomeSandwich.Booking.Customer.Controllers;

/// <summary>
/// Order controller.
/// </summary>
[ApiController]
[Route("api/orders")]
[ApiExplorerSettings(GroupName = "order")]
public class OrderController : ControllerBase
{
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator"></param>
    public OrderController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Create order.
    /// </summary>
    /// <param name="byCustomerCommand"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>New order.</returns>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<OrderCustomerSummaryDto> CreateOrder([FromBody] CreateOrderByCustomerCommand byCustomerCommand,
        CancellationToken cancellationToken)
        => await mediator.Send(byCustomerCommand, cancellationToken);

    /// <summary>
    /// Create order by admin
    /// </summary>
    /// <param name="byAdminCommand"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("admin")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<OrderCustomerSummaryDto> CreateOrderByAdmin([FromBody] CreateOrderByAdminCommand byAdminCommand,
        CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new GetUserByPhoneNumberQuery() { PhoneNumber = byAdminCommand.PhoneNumber },
                cancellationToken);
        if (user is not  null)
        {
            byAdminCommand.CustomerId = user.Id;
        }

        var order = await mediator.Send(byAdminCommand, cancellationToken);
        return order;
    }

    // /// <summary>
    // /// Send order accepted to customer.
    // /// </summary>
    // /// <param name="sendCommand"></param>
    // /// <param name="cancellationToken"></param>
    // /// <returns></returns>
    // [HttpPost("send")]
    // [ProducesResponseType(200)]
    // [ProducesResponseType(400)]
    // [ProducesResponseType(403)]
    // public async Task SendOrder([FromBody] SendOrderToCustomerCommand sendCommand,
    //     CancellationToken cancellationToken)
    //     => await mediator.Send(sendCommand, cancellationToken);

    /// <summary>
    /// Cancel order.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    [HttpPatch("{id:int}/cancel")]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task CancelOrder([FromRoute] int id, CancellationToken cancellationToken)
    {
        var cancelCommand = new SetOrderStatusCommand() { OrderStatus = OrderStatus.Canceled };
        await mediator.Send(cancelCommand, cancellationToken);
    }
}
