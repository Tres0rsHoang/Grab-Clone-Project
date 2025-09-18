using McMaster.Extensions.CommandLineUtils;
using SomeSandwich.Booking.Customer.Commands;

namespace SomeSandwich.Booking.Customer;

/// <summary>
/// Entry point class.
/// </summary>
[Command(Name = "booking")]
[Subcommand(typeof(CreateUser))]
internal sealed class Program
{
    private static WebApplication? app;

    public static async Task<int> Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var startup = new Startup(builder.Configuration);
        startup.ConfigureServices(builder.Services, builder.Environment);
        app = builder.Build();
        startup.Configure(app, app.Environment);

        // Command line processing.
        var commandLineApplication = new CommandLineApplication<Program>();
        using var scope = app.Services.CreateScope();
        commandLineApplication
            .Conventions
            .UseConstructorInjection(scope.ServiceProvider)
            .UseDefaultConventions();
        return await commandLineApplication.ExecuteAsync(args);
    }

    /// <summary>
    /// Command line application execution callback.
    /// </summary>
    /// <returns>Exit code.</returns>
    public async Task<int> OnExecuteAsync()
    {
        if (app == null)
        {
            throw new InvalidOperationException($"app is not initialized");
        }

        await app.InitAsync();
        await app.RunAsync();
        return 0;
    }
}
