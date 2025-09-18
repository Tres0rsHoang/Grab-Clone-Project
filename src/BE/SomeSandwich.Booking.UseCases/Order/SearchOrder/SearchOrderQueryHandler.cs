using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Saritasa.Tools.Common.Pagination;
using Saritasa.Tools.EFCore.Pagination;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Order.SearchOrder;

/// <summary>
/// Handler for <see cref="SearchOrderQuery"/>.
/// </summary>
internal class SearchOrderQueryHandler : IRequestHandler<SearchOrderQuery, PagedList<OrderSummaryDto>>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="appDbContext">Database context instance.</param>
    /// <param name="mapper">Automapper instance.</param>
    public SearchOrderQueryHandler(IAppDbContext appDbContext, IMapper mapper)
    {
        this.appDbContext = appDbContext;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<PagedList<OrderSummaryDto>> Handle(SearchOrderQuery query, CancellationToken cancellationToken)
    {
        var queryOrder = appDbContext.Orders
            .Include(e => e.Customer)
            .Include(e => e.Driver)
            .Include(e => e.PickupPoint)
            .Include(e => e.DestinationPoint)
            .AsQueryable();

        if (query.DriverId is not null)
        {
            queryOrder = queryOrder.Where(e => e.DriverId == query.DriverId);
        }

        if (query.CustomerId is not null)
        {
            queryOrder = queryOrder.Where(e => e.CustomerId == query.CustomerId);
        }

        if (query.OrderStatus is not null)
        {
            queryOrder = queryOrder.Where(e => e.Status == query.OrderStatus);
        }

        // query = CollectionUtils.OrderMultiple(
        //     query,
        //     OrderParsingDelegates.ParseSeparated(request.OrderBy.ToLower()),
        //     ("imdbid", e => e.ImdbId),
        //     ("runtime", e => e.Runtime),
        //     ("imdbrating", e => e.ImdbRating)
        // );

        var pagedList = await EFPagedListFactory.FromSourceAsync(
            queryOrder.ProjectTo<OrderSummaryDto>(mapper.ConfigurationProvider),
            query.Page,
            query.PageSize,
            cancellationToken
        );

        return pagedList;
    }
}
