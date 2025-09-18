using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SomeSandwich.Booking.Domain.Order.Enums;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.Domain.Order;

/// <summary>
/// Order entity.
/// </summary>
public class Order
{
    /// <summary>
    /// Order Id.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// Created at.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Updated at.
    /// </summary>
    public DateTime UpdateAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Customer Id.
    /// </summary>
    public int? CustomerId { get; set; }

    /// <summary>
    /// Customer.
    /// </summary>
    public User? Customer { get; set; }

    /// <summary>
    /// Driver Id.
    /// </summary>
    public int? DriverId { get; set; }

    /// <summary>
    /// Driver.
    /// </summary>
    public User? Driver { get; set; }

    /// <summary>
    /// Admin created.
    /// </summary>
    public int? AdminId { get; set; }

    /// <summary>
    /// Created by Admin.
    /// </summary>
    public User? Admin { get; set; }

    /// <summary>
    /// Order status.
    /// </summary>
    [Required]
    [DefaultValue(OrderStatus.Created)]
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    /// <summary>
    /// Pickup point Id.
    /// </summary>
    [Required]
    public int PickupPointId { get; set; }

    /// <summary>
    /// Pickup point.
    /// </summary>
    public Geolocation.Geolocation? PickupPoint { get; set; }

    /// <summary>
    /// Destination point Id.
    /// </summary>
    [Required]
    public int DestinationPointId { get; set; }

    /// <summary>
    /// Destination point.
    /// </summary>
    public Geolocation.Geolocation? DestinationPoint { get; set; }

    /// <summary>
    /// Price.
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// Driver Id.
    /// </summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>
    /// Rating.
    /// </summary>
    public int? Rating { get; set; }

    /// <summary>
    /// Created at.
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// Phone number.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;
}
