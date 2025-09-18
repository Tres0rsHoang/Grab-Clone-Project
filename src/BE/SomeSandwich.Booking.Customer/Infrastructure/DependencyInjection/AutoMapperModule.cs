using SomeSandwich.Booking.UseCases.Users.AuthenticateUser;

namespace SomeSandwich.Booking.Customer.Infrastructure.DependencyInjection;

/// <summary>
/// Register AutoMapper dependencies.
/// </summary>
internal class AutoMapperModule
{
    /// <summary>
    /// Register dependencies.
    /// </summary>
    /// <param name="services">Services.</param>
    public static void Register(IServiceCollection services)
    {
        services.AddAutoMapper(typeof(TokenModel).Assembly);
    }
}
