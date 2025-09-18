using MediatR;
using Saritasa.Tools.Domain.Exceptions;
using StackExchange.Redis;

namespace SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;

/// <summary>
/// Handler for <see cref="BookingDriverCommand"/>.
/// </summary>
public class BookingDriverCommandHandler : IRequestHandler<BookingDriverCommand, int>
{
    private readonly IDatabase redis;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="redis">Redis database instance.</param>
    public BookingDriverCommandHandler(IDatabase redis)
    {
        this.redis = redis;
    }

    /// <inheritdoc />
    public async Task<int> Handle(BookingDriverCommand command, CancellationToken cancellationToken)
    {
        var listDriversValue = await redis.ListRangeAsync(GetKey(command.OrderId));
        var driverIdAssign = listDriversValue.Select(e => int.Parse(e.ToString())).ToList();

        if (driverIdAssign.Count > 10)
        {
            throw new NotFoundException($"Cannot found driver near {command.Longitude}:{command.Latitude}");
        }

        var drivers = await redis.GeoRadiusAsync("DriverLocation", command.Longitude, command.Latitude, 10,
            GeoUnit.Kilometers);

        Console.WriteLine($"**** Found {drivers.Length} drivers ****");

        foreach (var driver in drivers)
        {
            Console.WriteLine($"**** Driver Id: {driver.ToString()} ****");

            if (driverIdAssign.Contains((int)driver.Member))
            {
                continue;
            }

            await redis.ListRightPushAsync(GetKey(command.OrderId), driver.Member);
            return (int)driver.Member;
        }

        return 2;
    }

    private string GetKey(int orderId)
    {
        return $"OrderId:{orderId}:AssignDriver";
    }
}
