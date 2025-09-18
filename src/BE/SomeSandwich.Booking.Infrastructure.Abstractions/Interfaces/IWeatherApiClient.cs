using SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

/// <summary>
///
/// </summary>
public interface IWeatherApiClient
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="lat"></param>
    /// <param name="lon"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<WeatherApiCurrentWeatherResponse> GetCurrentWeather(double lat, double lon,
        CancellationToken cancellationToken);
}
