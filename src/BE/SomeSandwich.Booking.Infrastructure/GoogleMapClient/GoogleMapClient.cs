using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using SomeSandwich.Booking.Domain.Geolocation;
using SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.Infrastructure.GoogleMapClient;

/// <inheritdoc cref="SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces.IGoogleMapClient" />
public class GoogleMapClient : IGoogleMapClient, IDisposable
{
    private readonly RestClient client;

    /// <summary>
    ///
    /// </summary>
    /// <param name="apiKey"></param>
    public GoogleMapClient(string apiKey)
    {
        var option = new RestClientOptions("https://maps.googleapis.com/maps/api")
        {
            Authenticator = new GoogleMapAuthenticator(apiKey)
        };

        client = new RestClient(option, configureSerialization: s => s.UseNewtonsoftJson());
    }

    /// <inheritdoc />
    public async Task<GoogleMapGeocodingResponse> GetCoordFromAddress(string address,
        CancellationToken cancellationToken)
    {
        var request = new RestRequest("geocode/json")
            .AddQueryParameter("address", address, encode: true);

        var response = await client.ExecuteGetAsync<GoogleMapGeocodingResponse>(request, cancellationToken);

        if (response is null)
        {
            throw new ArgumentException("Address is invalid", nameof(address));
        }

        response.ThrowIfError();

        return response.Data;
    }

    /// <inheritdoc />
    public async Task<int> GetDistance(List<Geolocation> origin, List<Geolocation> destination,
        CancellationToken cancellationToken)
    {
        var request = new RestRequest("directions/json");

        var destinationString = origin.Aggregate("",
            (current, geolocation) => current + (geolocation.Longitude + "," + geolocation.Latitude + "|"));
        destinationString = destinationString.Remove(destinationString.Length - 1);
        var originString = destination.Aggregate("",
            (current, geolocation) => current + (geolocation.Longitude + "," + geolocation.Latitude + "|"));
        originString = originString.Remove(originString.Length - 1);

        request.AddQueryParameter("origins", originString, encode: true);
        request.AddQueryParameter("destinations", destinationString, encode: true);
        request.AddQueryParameter("travelMode", "DRIVING", encode: true);
        request.AddQueryParameter("units", "imperial", encode: true);

        var response = await client.ExecuteGetAsync<GoogleMapDistanceResponse>(request, cancellationToken);

        return 0;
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
}

public class GoogleMapDistanceResponse
{
}
