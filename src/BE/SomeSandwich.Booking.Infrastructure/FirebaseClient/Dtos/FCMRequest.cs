namespace SomeSandwich.Booking.Infrastructure.FirebaseClient.Dtos;

/// <summary>
///
/// </summary>
public class FCMRequest
{
    /// <summary>
    ///
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    ///
    /// </summary>
    public FCMNotificationBody Notification { get; set; } = new();
}
