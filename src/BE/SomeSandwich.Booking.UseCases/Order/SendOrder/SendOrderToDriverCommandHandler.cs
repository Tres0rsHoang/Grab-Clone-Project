using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Location.Common.Dtos;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.SendOrder;

/// <summary>
/// Handler for <see cref="SendOrderToDriverCommand"/>.
/// </summary>
internal class SendOrderToDriverCommandHandler : IRequestHandler<SendOrderToDriverCommand>
{
    private readonly IAppDbContext appDbContext;
    private readonly IFirebaseClient client;
    private readonly IMapper mapper;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="client">Firebase cloud message client.</param>
    /// <param name="appDbContext"></param>
    /// <param name="mapper"></param>
    public SendOrderToDriverCommandHandler(IFirebaseClient client, IAppDbContext appDbContext, IMapper mapper)
    {
        this.client = client;
        this.appDbContext = appDbContext;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task Handle(SendOrderToDriverCommand toDriverCommand, CancellationToken cancellationToken)
    {
        var order = await appDbContext.Orders
            .Include(e => e.PickupPoint)
            .Include(e => e.DestinationPoint)
            .Include(e => e.Customer)
            .FirstAsync(e => e.Id == toDriverCommand.OrderId, cancellationToken);

        toDriverCommand.PickupPoint = mapper.Map<GeolocationDto>(order.PickupPoint);
        toDriverCommand.DestinationPoint = mapper.Map<GeolocationDto>(order.DestinationPoint);
        toDriverCommand.CustomerName = order.Customer.FullName;

        await client.SendNotificationToClient(toDriverCommand.DriverToken, "SEND_ORDER", toDriverCommand,
            cancellationToken);
    }
}
