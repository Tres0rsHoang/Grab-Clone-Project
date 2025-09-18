using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.Customer.Consumers;
using SomeSandwich.Booking.Customer.Infrastructure.DependencyInjection;
using SomeSandwich.Booking.Customer.Infrastructure.Middlewares;
using SomeSandwich.Booking.Customer.Infrastructure.Settings;
using SomeSandwich.Booking.Customer.Infrastructure.Startup;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.Infrastructure.DataAccess;
using SomeSandwich.Booking.UseCases.Driver.SendDriverInfo;
using SomeSandwich.Booking.UseCases.Location.SendDriverLocation;

namespace SomeSandwich.Booking.Customer;

/// <summary>
/// Entry point for ASP.NET Core app.
/// </summary>
public class Startup
{
    private readonly IConfiguration configuration;

    /// <summary>
    /// Entry point for web application.
    /// </summary>
    /// <param name="configuration">Global configuration.</param>
    public Startup(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    /// <summary>
    /// Configure application services on startup.
    /// </summary>
    /// <param name="services">Services to configure.</param>
    /// <param name="environment">Application environment.</param>
    public void ConfigureServices(IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddHealthChecks();

        // Swagger.
        services.AddSwaggerGen(new SwaggerGeneratorOptionsSetup().Setup);

        // CORS.
        services.AddCors(new CorsOptionsSetup(
            environment.IsDevelopment(),
            ""
        ).Setup);

        // Health check.
        Console.WriteLine($"DB_CONNECTION_STR: {Environment.GetEnvironmentVariable("DB_CONNECTION_STR")}");
        var databaseConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STR") ??
                                       configuration.GetConnectionString("AppDatabase");
        services.AddHealthChecks().AddSqlServer(databaseConnectionString);

        // MVC
        services.AddControllers().AddJsonOptions(new JsonOptionsSetup().Setup);
        services.Configure<ApiBehaviorOptions>(new ApiBehaviorOptionsSetup().Setup);

        // Identity
        services.AddIdentity<User, AppIdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();
        services.Configure<IdentityOptions>(new IdentityOptionsSetup().Setup);

        // JWT.
        var jwtSecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ??
                           configuration["Jwt:SecretKey"] ?? throw new ArgumentNullException("Jwt:SecretKey");
        var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ??
                        configuration["Jwt:Issuer"] ?? throw new ArgumentNullException("Jwt:Issuer");
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(new JwtBearerOptionsSetup(jwtSecretKey, jwtIssuer).Setup
            );

        // Database.
        services.AddDbContext<AppDbContext>(new DbContextOptionsSetup(databaseConnectionString).Setup);
        services.AddAsyncInitializer<DatabaseInitializer>();

        // Logging.
        services.AddLogging(new LoggingOptionsSetup(configuration, environment).Setup);

        // Application settings.
        services.Configure<AppSettings>(configuration.GetSection("Application"));

        // HTTP client.
        services.AddHttpClient();

        // Message Bus
        // var rabbitMqConnectionString = configuration.GetConnectionString("RabbitMq");
        services.AddMassTransit(x =>
        {
            var hostRabbitMq = environment.IsDevelopment() ? "157.245.152.93" : "rabbitmq";

            Console.WriteLine($"RabbitMQ host: {hostRabbitMq}");

            x.AddConsumers(typeof(DriverConfirmOrderConsumers).Assembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(hostRabbitMq, "/", rabbitmq =>
                {
                    rabbitmq.Username("admin");
                    rabbitmq.Password("Bb@1234");
                });

                cfg.UseRawJsonSerializer();
                cfg.ConfigureEndpoints(context, SnakeCaseEndpointNameFormatter.Instance);
            });
        });

        // Other dependencies.
        AutoMapperModule.Register(services);
        SystemModule.Register(services, environment);
        MediatRModule.Register(services);
        ApplicationModule.Register(services, configuration);
    }

    /// <summary>
    /// Configure web application.
    /// </summary>
    /// <param name="app">Application builder.</param>
    /// <param name="environment">Application environment.</param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment environment)
    {
        // Swagger
        // if (!environment.IsProduction())
        if (true)
        {
            app.UseSwagger();
            app.UseSwaggerUI(new SwaggerUIOptionsSetup().Setup);
        }

        // Custom middlewares.
        app.UseMiddleware<ApiExceptionMiddleware>();

        // MVC.
        app.UseRouting();

        // CORS.
        // app.UseCors(CorsOptionsSetup.CorsPolicyName);

        app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHealthChecks("/health-check",
                new HealthCheckOptionsSetup().Setup(
                    new HealthCheckOptions())
            );
            endpoints.Map("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });
            endpoints.MapControllers();
        });
    }
}
