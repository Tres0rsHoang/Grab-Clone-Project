using SomeSandwich.Booking.Domain.Geolocation;
using SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

/// <summary>
///
/// </summary>
public interface IGoogleMapClient
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="address"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GoogleMapGeocodingResponse> GetCoordFromAddress(string address, CancellationToken cancellationToken);

    /// <summary>
    /// Get distance between two points.
    /// </summary>
    /// <param name="origin"></param>
    /// <param name="destination"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> GetDistance(List<Geolocation> origin, List<Geolocation> destination, CancellationToken cancellationToken);
}
