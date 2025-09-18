using MediatR;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Users.SetFcmToken;

/// <summary>
/// Handler for <see cref="SetFcmTokenCommand"/>.
/// </summary>
public class SetFcmTokenCommandHandler : IRequestHandler<SetFcmTokenCommand>
{
    private readonly IAppDbContext appDbContext;
    private readonly ILoggedUserAccessor loggedUserAccessor;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="appDbContext">Database context instance.</param>
    /// <param name="loggedUserAccessor">Logged user accessor instance.</param>
    public SetFcmTokenCommandHandler(IAppDbContext appDbContext, ILoggedUserAccessor loggedUserAccessor)
    {
        this.appDbContext = appDbContext;
        this.loggedUserAccessor = loggedUserAccessor;
    }

    /// <inheritdoc />
    public async Task Handle(SetFcmTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = loggedUserAccessor.GetCurrentUserId();

        var user = await appDbContext.Users.GetAsync(e => e.Id == userId, cancellationToken);

        user.FcmToken = request.Token;

        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}
