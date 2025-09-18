using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SomeSandwich.Booking.UseCases.Users.AddUser;

/// <summary>
/// Command class for adding a new user.
/// </summary>
public class CreateUserCommand : IRequest
{
    /// <summary>
    /// First name of the user.
    /// </summary>
    [MaxLength(255)]
    [Required]
    required public string FirstName { get; set; }

    /// <summary>
    /// Last name of the user.
    /// </summary>
    [MaxLength(255)]
    [Required]
    required public string LastName { get; set; }

    /// <summary>
    /// Email address of the user.
    /// </summary>
    [MaxLength(100)]
    [Required]
    required public string Email { get; set; }

    /// <summary>
    /// Phone number of the user.
    /// </summary>
    [MaxLength(20)]
    [Required]
    required public string PhoneNumber { get; set; }

    /// <summary>
    /// Password of the user.
    /// </summary>
    [MaxLength(100)]
    [Required]
    required public string Password { get; set; }
}
