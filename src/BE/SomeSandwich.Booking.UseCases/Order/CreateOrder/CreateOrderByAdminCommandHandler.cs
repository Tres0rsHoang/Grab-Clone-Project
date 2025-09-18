using AutoMapper;
using MassTransit;
using MediatR;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Common.Services;
using SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.CreateOrder;

internal class
    CreateOrderByAdminCommandHandler : IRequestHandler<CreateOrderByAdminCommand, OrderCustomerSummaryDto>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;
    private readonly ILoggedUserAccessor loggedUserAccessor;
    private readonly IPublishEndpoint publishEndpoint;
    private readonly ILocationService locationService;

    internal class CreateOrderByAdminCommandMappingProfile: Profile
    {
        public CreateOrderByAdminCommandMappingProfile()
        {
            CreateMap<CreateOrderByAdminCommand, Domain.Order.Order>();
        }
    }

    public CreateOrderByAdminCommandHandler(ILoggedUserAccessor loggedUserAccessor, ILocationService locationService,
        IPublishEndpoint publishEndpoint, IMapper mapper, IAppDbContext appDbContext)
    {
        this.loggedUserAccessor = loggedUserAccessor;
        this.locationService = locationService;
        this.publishEndpoint = publishEndpoint;
        this.mapper = mapper;
        this.appDbContext = appDbContext;
    }

    public async Task<OrderCustomerSummaryDto> Handle(CreateOrderByAdminCommand request,
        CancellationToken cancellationToken)
    {
        var order = mapper.Map<Domain.Order.Order>(request);
        order.AdminId = request.AdminId;
        order.CustomerId = request.CustomerId;

        var pickupGeolocation =
            await locationService.GetGeolocation(request.PickupPointString, cancellationToken);
        var destinationGeolocation =
            await locationService.GetGeolocation(request.DestinationPointString, cancellationToken);

        order.PickupPointId = pickupGeolocation.Id;
        order.DestinationPointId = destinationGeolocation.Id;

        await appDbContext.Orders.AddAsync(order, cancellationToken);
        await appDbContext.SaveChangesAsync(cancellationToken);

        var orderCustomerSummaryDto = mapper.Map<OrderCustomerSummaryDto>(order);

        await publishEndpoint.Publish(
            new BookingDriverCommand { OrderId = order.Id, }, cancellationToken);

        return orderCustomerSummaryDto;
    }
}
