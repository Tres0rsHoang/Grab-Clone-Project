using MediatR;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Domain.Order.Enums;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Order.SetOrderStatus;

/// <summary>
/// Handler for <see cref="SetOrderStatusCommand"/>.
/// </summary>
internal class SetOrderStatusCommandHandler : IRequestHandler<SetOrderStatusCommand>
{
    private readonly IAppDbContext appDbContext;

    /// <summary>
    /// Constructor for <see cref="SetOrderStatusCommandHandler"/>.
    /// </summary>
    /// <param name="appDbContext">Database context instance.</param>
    public SetOrderStatusCommandHandler(IAppDbContext appDbContext)
    {
        this.appDbContext = appDbContext;
    }

    /// <inheritdoc />
    public async Task Handle(SetOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await appDbContext.Orders.GetAsync(e => e.Id == request.Id, cancellationToken);

        order.Status = request.OrderStatus;
        order.UpdateAt = DateTime.UtcNow;

        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}
