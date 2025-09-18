using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SomeSandwich.Booking.Domain.Order;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.Infrastructure.DataAccess.Configuration;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasOne(u => u.Driver)
            .WithOne(d => d.User)
            .HasForeignKey<Driver>(d => d.UserId);

        builder.HasMany(o => o.ListCustomerOrders)
            .WithOne(u => u.Customer)
            .HasForeignKey(o => o.CustomerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.ListDriverOrders)
            .WithOne(u => u.Driver)
            .HasForeignKey(o => o.DriverId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasMany(o => o.ListAdminOrders)
            .WithOne(u => u.Admin)
            .HasForeignKey(o => o.AdminId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
