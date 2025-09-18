using MediatR;
using Microsoft.AspNetCore.Identity;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.UseCases.Users.AuthenticateUser;

/// <summary>
/// Handler for <see cref="LogoutUserCommand"/>.
/// </summary>
public class LogoutUserCommandHandler : IRequestHandler<LogoutUserCommand>
{
    private readonly SignInManager<User> signInManager;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="signInManager">Signin manager instance.</param>
    public LogoutUserCommandHandler(SignInManager<User> signInManager)
    {
        this.signInManager = signInManager;
    }

    /// <inheritdoc />
    public async Task Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        await signInManager.SignOutAsync();
    }
}
