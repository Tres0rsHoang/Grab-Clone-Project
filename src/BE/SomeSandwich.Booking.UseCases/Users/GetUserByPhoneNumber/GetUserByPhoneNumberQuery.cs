using MediatR;
using System.ComponentModel.DataAnnotations;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.UseCases.Users.GetUserByPhoneNumber;

/// <summary>
/// Get user details by phone number.
/// </summary>
public record GetUserByPhoneNumberQuery : IRequest<UserDetailsDto?>
{
    /// <summary>
    /// User phone number.
    /// </summary>
    [Required]
    required public string PhoneNumber { get; init; } = string.Empty;
}
