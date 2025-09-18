using RestSharp;
using RestSharp.Authenticators;

namespace SomeSandwich.Booking.Infrastructure.GoogleMapClient;

internal class GoogleMapAuthenticator : AuthenticatorBase
{
    private readonly string apiKey;

    public GoogleMapAuthenticator(string apiKey) : base("")
    {
        this.apiKey = apiKey;
    }

    protected override async ValueTask<Parameter> GetAuthenticationParameter(string accessToken)
    {
        return new QueryParameter("key", apiKey);
    }
}
