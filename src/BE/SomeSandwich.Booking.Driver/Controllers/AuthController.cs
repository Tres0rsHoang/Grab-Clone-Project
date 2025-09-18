using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.Driver.Infrastructure.Web;
using SomeSandwich.Booking.UseCases.Users.AuthenticateUser;
using SomeSandwich.Booking.UseCases.Users.Common.Dtos;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.Driver.Controllers;

/// <summary>
/// Authentication controller.
/// </summary>
[ApiController]
[Route("api/auth")]
[ApiExplorerSettings(GroupName = "auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    public AuthController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    #region Authentication

    /// <summary>
    /// Authenticate user by email and password.
    /// </summary>
    /// <param name="command">Login command.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    [HttpPost]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<TokenModel> Authenticate([Required] LoginUserCommand command, CancellationToken cancellationToken)
    {
        return (await mediator.Send(command, cancellationToken)).TokenModel;
    }

    /// <summary>
    /// Logout current logging user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    [Authorize]
    [HttpPost("logout")]
    public async Task Logout(CancellationToken cancellationToken)
    {
        await mediator.Send(new LogoutUserCommand(), cancellationToken);
    }

    /// <summary>
    /// Get new token by refresh token.
    /// </summary>
    /// <param name="command">Refresh token command.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    /// <returns>New authentication and refresh tokens.</returns>
    [HttpPut]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public Task<TokenModel> RefreshToken([Required] RefreshTokenCommand command, CancellationToken cancellationToken)
        => mediator.Send(command, cancellationToken);

    /// <summary>
    /// Get current logged user info.
    /// </summary>
    /// <returns>Current logged user info.</returns>
    /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
    [HttpGet]
    [Authorize]
    public async Task<UserDto> GetMe(CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery { UserId = User.GetCurrentUserId() };

        return await mediator.Send(query, cancellationToken);
    }

    #endregion Authentication
}
