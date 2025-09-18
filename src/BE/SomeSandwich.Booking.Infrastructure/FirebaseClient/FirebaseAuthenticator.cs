using RestSharp;
using RestSharp.Authenticators;

namespace SomeSandwich.Booking.Infrastructure.FirebaseClient;

internal class FirebaseAuthenticator : AuthenticatorBase
{
    private readonly string apiKey;

    public FirebaseAuthenticator(string apiKey) : base("")
    {
        this.apiKey = apiKey;
    }

    protected override async ValueTask<Parameter> GetAuthenticationParameter(string accessToken)
    {
        return new HeaderParameter("Authorization", $"key={apiKey}");
    }
}
