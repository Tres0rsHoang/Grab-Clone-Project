using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.GetOrderById;

/// <summary>
/// Handler for <see cref="GetOrderByIdQuery"/>.
/// </summary>
public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderSummaryDto>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="appDbContext">Database context instance.</param>
    /// <param name="mapper">Mapper instance.</param>
    public GetOrderByIdQueryHandler(IAppDbContext appDbContext, IMapper mapper)
    {
        this.appDbContext = appDbContext;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<OrderSummaryDto> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order = await appDbContext.Orders
            .Include(e => e.PickupPoint)
            .Include(e => e.DestinationPoint)
            .FirstAsync(e => e.Id == query.Id, cancellationToken);

        return mapper.Map<OrderSummaryDto>(order);
    }
}
