using AutoMapper;
using SomeSandwich.Booking.UseCases.Location.Common.Dtos;
using StackExchange.Redis;

namespace SomeSandwich.Booking.UseCases.Location;

/// <summary>
/// Location mapping profile.
/// </summary>
public class LocationProfile : Profile
{
    /// <summary>
    /// Constructor.
    /// </summary>
    public LocationProfile()
    {
        CreateMap<GeoPosition, LocationDto>();
    }
}
