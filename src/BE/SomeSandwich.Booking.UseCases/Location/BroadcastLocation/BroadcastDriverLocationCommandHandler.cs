using MassTransit;
using MediatR;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using StackExchange.Redis;

namespace SomeSandwich.Booking.UseCases.Location.BroadcastLocation;

/// <summary>
/// Handler for <see cref="BroadcastDriverLocationCommandHandler"/>.
/// </summary>
public class BroadcastDriverLocationCommandHandler : IRequestHandler<BroadcastDriverLocationCommand>
{
    private readonly IDatabase cache;
    private readonly ILoggedUserAccessor loggedUserAccessor;
    private readonly IPublishEndpoint publishEndpoint;

    /// <summary>
    /// Constructor for <see cref="BroadcastDriverLocationCommandHandler"/>.
    /// </summary>
    /// <param name="cache">Cache instance.</param>
    /// <param name="loggedUserAccessor">Logged User Accessor instance.</param>
    /// <param name="publishEndpoint">Rabbitmq message queue instance.</param>
    public BroadcastDriverLocationCommandHandler(IDatabase cache, ILoggedUserAccessor loggedUserAccessor,
        IPublishEndpoint publishEndpoint)
    {
        this.cache = cache;
        this.loggedUserAccessor = loggedUserAccessor;
        this.publishEndpoint = publishEndpoint;
    }

    /// <inheritdoc />
    public async Task Handle(BroadcastDriverLocationCommand command, CancellationToken cancellationToken)
    {
        var driverId = loggedUserAccessor.GetCurrentUserId();

        await cache.SortedSetRemoveAsync("DriverLocation", driverId);
        var isSet = await cache.GeoAddAsync("DriverLocation", command.Longitude, command.Latitude, driverId);

        // await publishEndpoint.Publish(
        //     new SendDriverLocationCommand
        //     {
        //         DriverId = driverId, Longitude = command.Longitude, Latitude = command.Latitude
        //     }, cancellationToken);
    }
}
