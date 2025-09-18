using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.Infrastructure.FireBaseClient;
using SomeSandwich.Booking.Infrastructure.GoogleMapClient;
using SomeSandwich.Booking.Infrastructure.WeatherApiClient;

namespace SomeSandwich.Booking.Customer.Infrastructure.DependencyInjection;

/// <summary>
/// A module responsible for registering application services and dependencies.
/// </summary>
public class ApplicationModule
{
    /// <summary>
    /// Registers the required services and dependencies for the application.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The configuration containing necessary settings.</param>
    /// <exception cref="ArgumentException">Thrown when the Google Map API key is not provided in the configuration.</exception>
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        Console.WriteLine($"GOOGLEMAP_APIKEY: {Environment.GetEnvironmentVariable("GOOGLEMAP_APIKEY")}");
        var apiKeyGoogleMap = Environment.GetEnvironmentVariable("GOOGLEMAP_APIKEY")
                              ?? configuration["ApiKey:GoogleMap"]
                              ?? throw new ArgumentException("Not found google map api key", "ApiKey:GoogleMap");
        services.AddSingleton<IGoogleMapClient, GoogleMapClient>(_ => new GoogleMapClient(apiKeyGoogleMap));

        Console.WriteLine($"FCM_APIKEY: {Environment.GetEnvironmentVariable("FCM_APIKEY")}");
        var apiKeyFCM = Environment.GetEnvironmentVariable("FCM_APIKEY")
                        ?? configuration["ApiKey:FCM"]
                        ?? throw new ArgumentException("Not found fcm api key", "ApiKey:FCM");
        services.AddSingleton<IFirebaseClient, FirebaseClient>(provider =>
            new FirebaseClient(apiKeyFCM, provider.GetRequiredService<ILogger<FirebaseClient>>()));

        var apiKeyWeather = Environment.GetEnvironmentVariable("WEATHER_APIKEY")
                            ?? configuration["ApiKey:Weather"]
                            ?? throw new ArgumentException("Not found weather api key", "ApiKey:Weather");
        services.AddSingleton<IWeatherApiClient, WeatherApiClient>(_ => new WeatherApiClient(apiKeyWeather));

        var firebaseApiCredential = Environment.GetEnvironmentVariable("FIREBASE_CREDENTIAL")
                                    ?? configuration["ApiKey:Firebase"]
                                    ?? throw new ArgumentException("Not found firebase api key", "ApiKey:Firebase");
        var builder = new FirestoreClientBuilder { JsonCredentials = firebaseApiCredential };
        services.AddScoped<FirestoreDb>(_ => FirestoreDb.Create("grabclone-df519", builder.Build()));
    }
}
