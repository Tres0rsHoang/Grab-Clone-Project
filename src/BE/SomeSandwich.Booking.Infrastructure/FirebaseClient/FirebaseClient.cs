using Microsoft.Extensions.Logging;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.Infrastructure.FirebaseClient;
using SomeSandwich.Booking.Infrastructure.FirebaseClient.Dtos;

namespace SomeSandwich.Booking.Infrastructure.FireBaseClient;

/// <summary>
/// Firebase cloud message client for send notification for other device.
/// </summary>
public class FirebaseClient : IFirebaseClient, IDisposable
{
    private readonly ILogger<FirebaseClient> logger;
    private readonly IRestClient client;

    /// <summary>
    /// Constructor for <see cref="FirebaseClient"/>.
    /// </summary>
    /// <param name="apiKey"></param>
    /// <param name="logger"></param>
    public FirebaseClient(string apiKey, ILogger<FirebaseClient> logger)
    {
        this.logger = logger;
        var option = new RestClientOptions("https://fcm.googleapis.com/fcm")
        {
            Authenticator = new FirebaseAuthenticator(apiKey)
        };

        client = new RestClient(option, configureSerialization: s => s.UseNewtonsoftJson());
    }

    /// <inheritdoc />
    public async Task SendNotificationToClient(string to, string title, dynamic body,
        CancellationToken cancellationToken)
    {
        var requestBody = new FCMRequest { To = to, Notification = new() { Title = title, Body = body } };

        var request = new RestRequest("send")
            .AddJsonBody(requestBody);

        var response = await client.ExecutePostAsync<FcmResponseDto>(request, cancellationToken);

        response.ThrowIfError();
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
