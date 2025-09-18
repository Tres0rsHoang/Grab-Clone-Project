using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SomeSandwich.Booking.Driver.Infrastructure.Web;
using SomeSandwich.Booking.UseCases.Users.AddUser;
using SomeSandwich.Booking.UseCases.Users.SetFcmToken;

namespace SomeSandwich.Booking.Driver.Controllers;

/// <summary>
/// User controller.
/// </summary>
[ApiController]
[Route("api/user")]
[ApiExplorerSettings(GroupName = "user")]
public class UserController : ControllerBase
{
    private readonly IMediator mediator;

    /// <summary>
    /// Constructor.
    /// </summary>
    public UserController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Adds a new user.
    /// </summary>
    /// <param name="command">The command containing user information.</param>
    /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
    /// <returns></returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpPost]
    public async Task CreateUser([Required] CreateUserCommand command, CancellationToken cancellationToken)
        => await mediator.Send(command, cancellationToken);

    /// <summary>
    /// Sets the Firebase Cloud Messaging (FCM) token for current user.
    /// </summary>
    /// <param name="command">The command containing the FCM token.</param>
    /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
    [Authorize]
    [HttpPost("fcm-token")]
    public async Task SetFcmToken([Required] SetFcmTokenCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
    }
}
