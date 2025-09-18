using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Saritasa.Tools.Common.Utils;
using SomeSandwich.Booking.Domain.Users.Enums;
using SomeSandwich.Booking.UseCases.Users.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Users.GetUserById;

/// <summary>
/// User details.
/// </summary>
public class UserDetailsDto : UserDto
{
    /// <summary>
    /// User email.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// First Name.
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Last Name.
    /// </summary>
    public string LastName { get; set; }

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
}
