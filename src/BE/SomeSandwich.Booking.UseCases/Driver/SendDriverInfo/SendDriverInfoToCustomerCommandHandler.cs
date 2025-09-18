using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using MediatR;

namespace SomeSandwich.Booking.UseCases.Driver.SendDriverInfo;

internal class SendDriverInfoToCustomerCommandHandler : IRequestHandler<SendDriverInfoToCustomerCommand>
{
    private readonly FirestoreDb firestoreDb;

    public SendDriverInfoToCustomerCommandHandler(FirestoreDb firestoreDb)
    {
        this.firestoreDb = firestoreDb;
    }

    public async Task Handle(SendDriverInfoToCustomerCommand request, CancellationToken cancellationToken)
    {
        DocumentReference docRef = firestoreDb.Collection("currentInfo").Document(request.CustomerToken);

        var user = new Dictionary<string, object>
        {
            { "CustomerToken", request.CustomerToken },
            { "DriverId", request.DriverId },
            { "FullName", request.FullName },
            { "PhoneNumber", request.PhoneNumber },
            { "CarNumber", request.CarNumber },
            { "CarModel", request.CarModel },
            { "CarColor", request.CarColor },
        };
        await docRef.SetAsync(user, cancellationToken: cancellationToken);
    }
}
