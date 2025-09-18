using RestSharp;
using RestSharp.Authenticators;

namespace SomeSandwich.Booking.Infrastructure.WeatherApiClient;

internal class WeatherApiAuthenticator : AuthenticatorBase
{
    private readonly string apiKey;

    /// <summary>
    /// Creates a new instance of the authenticator
    /// </summary>
    /// <param name="apiKey"></param>
    public WeatherApiAuthenticator(string apiKey) : base("")
    {
        this.apiKey = apiKey;
    }



    protected override async ValueTask<Parameter> GetAuthenticationParameter(string accessToken)
    {
        return new QueryParameter("key", apiKey);
    }
}
