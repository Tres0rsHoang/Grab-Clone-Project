using Google.Cloud.Firestore;
using MediatR;

namespace SomeSandwich.Booking.UseCases.Location.SendDriverLocation;

/// <summary>
/// Handler for <see cref="SendDriverLocationCommand"/>.
/// </summary>
internal class SendDriverLocationCommandHandler : IRequestHandler<SendDriverLocationCommand>
{
    private readonly FirestoreDb firestoreDb;

    /// <summary>
    /// Constructor for <see cref="SendDriverLocationCommandHandler"/>.
    /// </summary>
    /// <param name="firestoreDb">Firestore database instance.</param>
    public SendDriverLocationCommandHandler(FirestoreDb firestoreDb)
    {
        this.firestoreDb = firestoreDb;
    }

    /// <inheritdoc />
    public async Task Handle(SendDriverLocationCommand request, CancellationToken cancellationToken)
    {
    }
}
