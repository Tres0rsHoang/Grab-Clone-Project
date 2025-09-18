using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SomeSandwich.Booking.Domain.Order;

namespace SomeSandwich.Booking.Infrastructure.DataAccess.Configuration;

internal class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // builder.HasOne(o => o.Customer)
        //     .WithMany(u => u.ListCustomerOrders)
        //     .HasForeignKey(o => o.CustomerId)
        //     .IsRequired();
        //
        // builder.HasOne(o => o.Driver)
        //     .WithMany(u => u.ListDriverOrders)
        //     .HasForeignKey(o => o.DriverId)
        //     .IsRequired();
        //
        // builder.HasOne(o => o.CreatedByUser)
        //     .WithMany(u => u.ListCreatedOrders)
        //     .HasForeignKey(o => o.CreatedByUserId)
        //     .IsRequired(false);
    }
}
