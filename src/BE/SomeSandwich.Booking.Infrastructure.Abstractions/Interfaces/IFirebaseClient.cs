namespace SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

/// <summary>
///
/// </summary>
public interface IFirebaseClient
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="to"></param>
    /// <param name="title"></param>
    /// <param name="body"></param>
    /// <returns></returns>
    Task SendNotificationToClient(string to, string title, dynamic body, CancellationToken cancellationToken);
}
