using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.Infrastructure.GoogleMapClient;

namespace SomeSandwich.Booking.Infrastructure.WeatherApiClient;

/// <inheritdoc cref="SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces.IWeatherApiClient"/>
public class WeatherApiClient : IWeatherApiClient, IDisposable
{
    private readonly RestClient client;

    /// <summary>
    ///
    /// </summary>
    /// <param name="apiKey"></param>
    public WeatherApiClient(string apiKey)
    {
        var option = new RestClientOptions("http://api.weatherapi.com/v1")
        {
            Authenticator = new WeatherApiAuthenticator(apiKey)
        };

        client = new RestClient(option, configureSerialization: s => s.UseNewtonsoftJson());
    }

    private bool disposed;

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the object and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">True if call from Dispose method, false if call from finalizer.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                client.Dispose();
            }

            disposed = true;
        }
    }

    /// <inheritdoc />
    public async Task<WeatherApiCurrentWeatherResponse> GetCurrentWeather(double lat, double lon,
        CancellationToken cancellationToken)
    {
        var request = new RestRequest("current.json")
            .AddQueryParameter("q", $"{lat},{lon}");

        var response = await client.ExecuteGetAsync<WeatherApiCurrentWeatherResponse>(request, cancellationToken);

        if (response is null)
        {
            throw new ArgumentException("Geolocation is invalid");
        }

        return response.Data;
    }
}
