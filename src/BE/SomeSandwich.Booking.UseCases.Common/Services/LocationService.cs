using Microsoft.EntityFrameworkCore;
using SomeSandwich.Booking.Domain.Geolocation;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Common.Services;

/// <summary>
/// Location service.
/// </summary>
public interface ILocationService
{
    /// <summary>
    /// Get geolocation by address.
    /// </summary>
    /// <param name="address"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Geolocation> GetGeolocation(string address, CancellationToken cancellationToken);
}

/// <summary>
/// Location service.
/// </summary>
public class LocationService : ILocationService
{
    private readonly IAppDbContext appDbContext;
    private readonly IGoogleMapClient googleMapClient;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="appDbContext"></param>
    /// <param name="googleMapClient"></param>
    public LocationService(IAppDbContext appDbContext, IGoogleMapClient googleMapClient)
    {
        this.appDbContext = appDbContext;
        this.googleMapClient = googleMapClient;
    }

    /// <summary>
    /// Get geolocation by address.
    /// </summary>
    /// <param name="address"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<Geolocation> GetGeolocation(string address, CancellationToken cancellationToken)
    {
        var geolocation = await appDbContext.Geolocations
            .FirstOrDefaultAsync(g => g.Location == address, cancellationToken);

        if (geolocation is not null)
        {
            return geolocation;
        }

        var response = await googleMapClient.GetCoordFromAddress(address, cancellationToken);

        var coordDetail = response.CoordDetail.FirstOrDefault();
        if (coordDetail is null)
        {
            throw new Exception("Google map API key hết free rồi - Tìm cái khác đê");
        }
        var locationDetail = coordDetail.GeometryDetail.LocationDetail;
        geolocation = new Geolocation
        {
            Location = address,
            Longitude = (double)locationDetail.Longtitude,
            Latitude = (double)locationDetail.Latitude
        };

        await appDbContext.Geolocations.AddAsync(geolocation, cancellationToken);
        await appDbContext.SaveChangesAsync(cancellationToken);

        return geolocation;
    }
}
