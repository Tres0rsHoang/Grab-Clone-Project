using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Saritasa.Tools.Common.Utils;
using SomeSandwich.Booking.Domain.Users.Enums;

namespace SomeSandwich.Booking.Domain.Users;

/// <summary>
/// User entity.
/// </summary>
public class User : IdentityUser<int>
{
    /// <summary>
    /// First Name.
    /// </summary>
    [MaxLength(255)]
    [Required]
    required public string FirstName { get; set; }

    /// <summary>
    /// Last Name.
    /// </summary>
    [MaxLength(255)]
    [Required]
    required public string LastName { get; set; }

    /// <summary>
    /// Full name, concat of first name and last name.
    /// </summary>
    public string FullName => StringUtils.JoinIgnoreEmpty(" ", FirstName, LastName);

    /// <summary>
    /// User role.
    /// </summary>
    [Required]
    [DefaultValue(UserRole.Customer)]
    public UserRole Role { get; set; } = UserRole.Customer;

    /// <summary>
    /// Client token to send notification via firebase cloud message.
    /// </summary>
    public string FcmToken { get; set; } = string.Empty;

    /// <summary>
    /// The date when user last logged in.
    /// </summary>
    public DateTime? LastLogin { get; set; }

    /// <summary>
    /// Last token reset data. Before the data all generate login tokens are considered
    /// not valid. Must be in UTC format.
    /// </summary>
    public DateTime LastTokenResetAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Driver.
    /// </summary>
    public Driver? Driver { get; set; }

    /// <summary>
    /// List of orders created by user.
    /// </summary>
    public virtual ICollection<Order.Order> ListAdminOrders { get; set; } = new List<Order.Order>();

    /// <summary>
    /// List of orders where user is customer.
    /// </summary>
    public virtual ICollection<Order.Order> ListCustomerOrders { get; set; } = new List<Order.Order>();

    /// <summary>
    /// List of orders where user is driver.
    /// </summary>
    public virtual ICollection<Order.Order> ListDriverOrders { get; set; } = new List<Order.Order>();
}
