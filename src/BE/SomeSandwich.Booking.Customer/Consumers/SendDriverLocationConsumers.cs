using MassTransit;
using MediatR;
using SomeSandwich.Booking.UseCases.Location.SendDriverLocation;

namespace SomeSandwich.Booking.Customer.Consumers;

/// <summary>
/// Consumer for handling <see cref="SendDriverLocationCommand"/>.
/// </summary>
public class SendDriverLocationConsumers : IConsumer<SendDriverLocationCommand>
{
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator">Mediator instance.</param>
    public SendDriverLocationConsumers(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<SendDriverLocationCommand> context)
    {
        // var order = await mediator.Send(new GetOrderByIdQuery { Id = context.Message.OrderId });
        //
        // var driverId = await mediator.Send(context.Message);
        // var driver = await mediator.Send(new GetUserByIdQuery { UserId = driverId });
        //
        // await mediator.Send(new SendOrderToDriverCommand
        // {
        //     OrderId = order.Id,
        //     DriverToken = driver.FcmToken,
        //     CustomerName = order.CustomerName,
        //     CustomerPhoneNumber = order.CustomerPhoneNumber,
        //     PickupPoint = order.PickupPoint,
        //     DestinationPoint = order.DestinationPoint,
        //     CreatedAt = order.CreatedAt,
        //     Price = order.Price
        // });
    }
}
