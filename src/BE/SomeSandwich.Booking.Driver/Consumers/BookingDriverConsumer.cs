using MassTransit;
using MediatR;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;
using SomeSandwich.Booking.UseCases.Order.GetOrderById;
using SomeSandwich.Booking.UseCases.Order.SendOrder;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.Driver.Consumers;

/// <summary>
/// Consumer for handling booking driver commands.
/// </summary>
public class BookingDriverConsumer : IConsumer<BookingDriverCommand>
{
    private readonly ILogger<BookingDriverConsumer> logger;
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator">Mediator instance.</param>
    /// <param name="logger"></param>
    public BookingDriverConsumer(IMediator mediator, ILogger<BookingDriverConsumer> logger)
    {
        this.mediator = mediator;
        this.logger = logger;
    }

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<BookingDriverCommand> context)
    {
        var order = await mediator.Send(new GetOrderByIdQuery { Id = context.Message.OrderId });

        var driverId = await mediator.Send(context.Message);
        var driver = await mediator.Send(new GetUserByIdQuery { UserId = driverId });

        await mediator.Send(new SendOrderToDriverCommand
        {
            OrderId = order.Id,
            DriverToken = driver.FcmToken,
            CustomerName = order.CustomerName,
            CustomerPhoneNumber = order.PhoneNumber,
            PickupPoint = order.PickupPoint,
            DestinationPoint = order.DestinationPoint,
            CreatedAt = order.CreatedAt,
            Price = order.Price
        });
    }
}
