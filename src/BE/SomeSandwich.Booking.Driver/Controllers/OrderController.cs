using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Saritasa.Tools.Common.Pagination;
using Saritasa.Tools.Domain.Exceptions;
using SomeSandwich.Booking.Domain.Order.Enums;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;
using SomeSandwich.Booking.UseCases.Order.AssignDriverToOrder;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;
using SomeSandwich.Booking.UseCases.Order.GetOrderById;
using SomeSandwich.Booking.UseCases.Order.SearchOrder;
using SomeSandwich.Booking.UseCases.Order.SendOrder;
using SomeSandwich.Booking.UseCases.Order.SetOrderStatus;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.Driver.Controllers;

/// <summary>
/// Order controller.
/// </summary>
[Authorize]
[ApiController]
[Route("api/order")]
[ApiExplorerSettings(GroupName = "order")]
public class OrderController : ControllerBase
{
    private readonly IMediator mediator;
    private readonly IMapper mapper;
    private readonly ILoggedUserAccessor loggedUserAccessor;

    /// <summary>
    /// Constructor for <see cref="OrderController"/>.
    /// </summary>
    /// <param name="mediator">Mediator instance.</param>
    /// <param name="loggedUserAccessor">Logged User accessor instance.</param>
    /// <param name="mapper"></param>
    public OrderController(IMediator mediator, ILoggedUserAccessor loggedUserAccessor, IMapper mapper)
    {
        this.mediator = mediator;
        this.loggedUserAccessor = loggedUserAccessor;
        this.mapper = mapper;
    }

    /// <summary>
    /// Searches for orders.
    /// </summary>
    /// <param name="query">The search query parameters.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    /// <returns>Paged list of order summaries.</returns>
    [HttpGet]
    public async Task<ActionResult<PagedListMetadataDto<OrderSummaryDto>>> SearchOrder(
        [FromQuery] SearchOrderQuery query,
        CancellationToken cancellationToken)
    {
        query.DriverId ??= loggedUserAccessor.GetCurrentUserId();

        var orders = await mediator.Send(query, cancellationToken);

        return orders.ToMetadataObject();
    }

    /// <summary>
    /// Sends an order request to a driver.
    /// </summary>
    /// <param name="toDriverCommand">The command to send the order to the driver.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    [HttpPost("send")]
    public async Task<ActionResult> SendOrderToDriver([FromBody] SendOrderToDriverCommand toDriverCommand,
        CancellationToken cancellationToken)
    {
        await mediator.Send(toDriverCommand, cancellationToken);

        return Ok();
    }

    /// <summary>
    /// Set status of order.
    /// </summary>
    /// <param name="command">The command to change status of order.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    [HttpPatch("status")]
    public async Task<ActionResult> SetOrderStatus([FromBody] SetOrderStatusCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);

        if (command.OrderStatus == OrderStatus.Rejected)
        {
            var orderSummaryDto = await mediator.Send(new GetOrderByIdQuery { Id = command.Id }, cancellationToken);

            var bookingDriverCommand = new BookingDriverCommand
            {
                OrderId = orderSummaryDto.Id,
                Longitude = orderSummaryDto.PickupPoint.Longitude,
                Latitude = orderSummaryDto.PickupPoint.Latitude,
            };

            try
            {
                var driverId = await mediator.Send(bookingDriverCommand, cancellationToken);
                var driver = await mediator.Send(new GetUserByIdQuery { UserId = driverId }, cancellationToken);

                await mediator.Send(
                    new SendOrderToDriverCommand
                    {
                        OrderId = orderSummaryDto.Id,
                        DriverToken = driver.FcmToken,
                        CustomerName = orderSummaryDto.CustomerName,
                        CustomerPhoneNumber = orderSummaryDto.PhoneNumber,
                        PickupPoint = orderSummaryDto.PickupPoint,
                        DestinationPoint = orderSummaryDto.DestinationPoint,
                        CreatedAt = orderSummaryDto.CreatedAt,
                        Price = orderSummaryDto.Price
                    }, cancellationToken);
            }
            catch (NotFoundException exception)
            {
                // Notice customer that cannot found driver.
            }
        }

        // Driver accept.
        var assignDriverToOrderCommand = new AssignDriverToOrderCommand { OrderId = command.Id };

        var order = await mediator.Send(assignDriverToOrderCommand, cancellationToken);

        if (order.CustomerId is null)
        {
            return Ok();
        }

        return Ok();
    }
}
