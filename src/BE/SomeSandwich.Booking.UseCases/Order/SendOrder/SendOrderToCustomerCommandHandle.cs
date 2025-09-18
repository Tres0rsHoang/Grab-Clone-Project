using MediatR;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Order.SendOrder;

/// <summary>
/// Handler for <see cref="SendOrderToCustomerCommand"/>.
/// </summary>
public class SendOrderToCustomerCommandHandle : IRequestHandler<SendOrderToCustomerCommand>
{
    private readonly IFirebaseClient client;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="client"></param>
    public SendOrderToCustomerCommandHandle(IFirebaseClient client)
    {
        this.client = client;
    }

    /// <inheritdoc />
    public async Task Handle(SendOrderToCustomerCommand request, CancellationToken cancellationToken)
    {
        await client.SendNotificationToClient(request.CustomerToken, "ORDER_ACCEPTED", request, cancellationToken);
    }
}
