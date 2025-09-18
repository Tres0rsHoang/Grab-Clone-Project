using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SomeSandwich.Booking.Domain.Geolocation;
using SomeSandwich.Booking.Domain.Order;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

/// <summary>
/// Application abstraction for unit of work.
/// </summary>
public interface IAppDbContext : IDbContextWithSets, IDisposable
{
    /// <summary>
    /// Database.
    /// </summary>
    public DatabaseFacade Database { get; }

    /// <summary>
    /// Geolocations.
    /// </summary>
    public DbSet<Geolocation> Geolocations { get; }

    /// <summary>
    /// Users.
    /// </summary>
    DbSet<User> Users { get; }

    /// <summary>
    /// Driver info.
    /// </summary>
    DbSet<Driver> Drivers { get; }

    /// <summary>
    /// Orders.
    /// </summary>
    DbSet<Order> Orders { get; }

    /// <summary>
    /// Weather lookup
    /// </summary>
    DbSet<WeatherLookup> WeatherLookups { get; }
}
