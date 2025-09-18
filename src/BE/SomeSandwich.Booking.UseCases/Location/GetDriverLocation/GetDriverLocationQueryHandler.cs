using AutoMapper;
using MediatR;
using Saritasa.Tools.Domain.Exceptions;
using SomeSandwich.Booking.UseCases.Location.Common.Dtos;
using StackExchange.Redis;

namespace SomeSandwich.Booking.UseCases.Location.GetDriverLocation;

/// <summary>
/// Handler for <see cref="GetDriverLocationQuery"/>.
/// </summary>
internal class GetDriverLocationQueryHandler : IRequestHandler<GetDriverLocationQuery, LocationDto>
{
    private readonly IDatabase redis;
    private readonly IMapper mapper;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="redis">Redis instance.</param>
    /// <param name="mapper">Mapper instance.</param>
    public GetDriverLocationQueryHandler(IDatabase redis, IMapper mapper)
    {
        this.redis = redis;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<LocationDto> Handle(GetDriverLocationQuery query, CancellationToken cancellationToken)
    {
        var location = await redis.GeoPositionAsync("DriverLocation", query.DriverId);

        if (location is null)
        {
            throw new NotFoundException("Not found location of driver");
        }

        return mapper.Map<LocationDto>(location.Value);
    }
}
