using AutoMapper;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Driver.SendDriverInfo;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.AssignDriverToOrder;

internal class AssignDriverToOrderCommandHandle : IRequestHandler<AssignDriverToOrderCommand, OrderCustomerSummaryDto>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;
    private readonly ILoggedUserAccessor loggedUserAccessor;
    private readonly ILogger<AssignDriverToOrderCommandHandle> logger;
    private readonly IPublishEndpoint publisherEndpoint;

    public AssignDriverToOrderCommandHandle(IAppDbContext appDbContext, IMapper mapper,
        ILoggedUserAccessor loggedUserAccessor, ILogger<AssignDriverToOrderCommandHandle> logger,
        IPublishEndpoint publisherEndpoint)
    {
        this.appDbContext = appDbContext;
        this.mapper = mapper;
        this.loggedUserAccessor = loggedUserAccessor;
        this.logger = logger;
        this.publisherEndpoint = publisherEndpoint;
    }

    public async Task<OrderCustomerSummaryDto> Handle(AssignDriverToOrderCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = loggedUserAccessor.GetCurrentUserId();

        var order = await appDbContext.Orders.GetAsync(e => e.Id == request.OrderId, cancellationToken);
        order.DriverId = currentUserId;
        order.UpdateAt = DateTime.UtcNow;

        await appDbContext.SaveChangesAsync(cancellationToken);
        var orderNew = await appDbContext.Orders
            .Include(e => e.Customer)
            .Include(e => e.Driver)
            .ThenInclude(d => d!.Driver)
            .GetAsync(e => e.Id == request.OrderId, cancellationToken);
        var orderDto = mapper.Map<OrderCustomerSummaryDto>(order);
        if (orderDto.CustomerId is not null)
        {
            await publisherEndpoint.Publish(
                new SendDriverInfoToCustomerCommand()
                {
                    DriverId = orderDto.DriverId, CustomerId = orderDto.CustomerId.Value
                },
                cancellationToken);
        }

        return orderDto;
    }
}
