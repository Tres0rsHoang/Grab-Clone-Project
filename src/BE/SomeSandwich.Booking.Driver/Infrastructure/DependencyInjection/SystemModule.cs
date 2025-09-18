using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using Microsoft.AspNetCore.Mvc.Rendering;
using SomeSandwich.Booking.Driver.Infrastructure.Jwt;
using SomeSandwich.Booking.Driver.Infrastructure.Web;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.Infrastructure.DataAccess;
using SomeSandwich.Booking.UseCases.Common.Services;
using SomeSandwich.Booking.UseCases.Users.AuthenticateUser;
using StackExchange.Redis;

namespace SomeSandwich.Booking.Driver.Infrastructure.DependencyInjection;

/// <summary>
/// System specific dependencies.
/// </summary>
public class SystemModule
{
    /// <summary>
    /// Register dependencies.
    /// </summary>
    /// <param name="services">Services.</param>
    /// <param name="environment"></param>
    public static void Register(IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddSingleton<IJsonHelper, SystemTextJsonHelper>();
        services.AddScoped<IAuthenticationTokenService, SystemJwtTokenService>();
        services.AddScoped<IAppDbContext, AppDbContext>();
        services.AddScoped<ILoggedUserAccessor, LoggedUserAccessor>();
        services.AddScoped<ILocationService, LocationService>();

        services.AddScoped<IDatabase>(_ =>
        {
            var redisHost = environment.IsDevelopment() ? "157.245.152.93" : "redis-stack-server";

            var redis = ConnectionMultiplexer.Connect($"{redisHost},abortConnect=false");
            return redis.GetDatabase();
        });
    }
}
