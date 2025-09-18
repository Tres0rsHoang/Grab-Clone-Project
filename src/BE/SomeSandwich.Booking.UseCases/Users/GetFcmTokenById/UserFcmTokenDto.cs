using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.UseCases.Users.GetFcmTokenById;

/// <summary>
/// User FCM token.
/// </summary>
public class UserFcmTokenDto
{
    /// <inheritdoc cref="User.FcmToken"/>
    public string FcmToken { get; set; } = string.Empty;
}
