using AutoMapper;
using MassTransit;
using MediatR;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Common.Services;
using SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.CreateOrder;

/// <summary>
/// Handle for <see cref="CreateOrderByCustomerCommand"/>.
/// </summary>
internal class
    CreateOrderByCustomerCommandHandler : IRequestHandler<CreateOrderByCustomerCommand, OrderCustomerSummaryDto>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;
    private readonly ILoggedUserAccessor loggedUserAccessor;
    private readonly IPublishEndpoint publishEndpoint;
    private readonly ILocationService locationService;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="appDbContext">Database context instance.</param>
    /// <param name="mapper">Mapper instance.</param>
    /// <param name="loggedUserAccessor">Logged user accessor instance.</param>
    /// <param name="publishEndpoint">RabbitMq instance.</param>
    /// <param name="locationService">Location service instance.</param>
    public CreateOrderByCustomerCommandHandler(
        IAppDbContext appDbContext,
        IMapper mapper, ILoggedUserAccessor loggedUserAccessor,
        IPublishEndpoint publishEndpoint, ILocationService locationService)
    {
        this.appDbContext = appDbContext;
        this.mapper = mapper;
        this.loggedUserAccessor = loggedUserAccessor;
        this.publishEndpoint = publishEndpoint;
        this.locationService = locationService;
    }

    /// <summary>
    /// Handle <see cref="CreateOrderByCustomerCommand"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<OrderCustomerSummaryDto> Handle(CreateOrderByCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = loggedUserAccessor.GetCurrentUserId();

        var order = mapper.Map<Domain.Order.Order>(request);
        var user = await appDbContext.Users.GetAsync(u => u.Id == currentUserId, cancellationToken);
        order.CustomerId = user.Id;
        order.PhoneNumber = user.PhoneNumber ?? "";

        var pickupGeolocation =
            await locationService.GetGeolocation(request.PickupPointString, cancellationToken);
        var destinationGeolocation =
            await locationService.GetGeolocation(request.DestinationPointString, cancellationToken);

        order.PickupPointId = pickupGeolocation.Id;
        order.DestinationPointId = destinationGeolocation.Id;

        // var weather = await locationService.GetWeather(pickupGeolocation.Latitude, pickupGeolocation.Longitude,
        //     cancellationToken);

        // order.Rating = weather;

        appDbContext.Orders.Add(order);
        await appDbContext.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new BookingDriverCommand
            {
                OrderId = order.Id, Longitude = pickupGeolocation.Longitude, Latitude = pickupGeolocation.Latitude
            }, cancellationToken);

        return mapper.Map<OrderCustomerSummaryDto>(order);
    }
}
