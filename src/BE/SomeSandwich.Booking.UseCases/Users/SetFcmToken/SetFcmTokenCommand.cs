using MediatR;

namespace SomeSandwich.Booking.UseCases.Users.SetFcmToken;

/// <summary>
/// Command to set token for user.
/// </summary>
public class SetFcmTokenCommand : IRequest
{
    /// <summary>
    /// Token.
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
