using MediatR;

namespace SomeSandwich.Booking.UseCases.Users.GetFcmTokenById;

/// <summary>
/// Get user FCM token by identifier.
/// </summary>
public record GetFcmTokenByIdQuery : IRequest<UserFcmTokenDto>
{
    /// <summary>
    /// User id.
    /// </summary>
    public int UserId { get; init; }
}
