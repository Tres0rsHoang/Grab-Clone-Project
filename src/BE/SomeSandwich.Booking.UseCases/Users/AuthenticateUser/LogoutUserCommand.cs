using MediatR;

namespace SomeSandwich.Booking.UseCases.Users.AuthenticateUser;

/// <summary>
/// Command for sign out current logging user.
/// </summary>
public class LogoutUserCommand : IRequest
{
}
