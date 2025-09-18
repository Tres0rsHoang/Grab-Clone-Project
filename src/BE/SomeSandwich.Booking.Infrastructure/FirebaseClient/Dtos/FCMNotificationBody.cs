namespace SomeSandwich.Booking.Infrastructure.FirebaseClient.Dtos;

/// <summary>
///
/// </summary>
public class FCMNotificationBody
{
    /// <summary>
    ///
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    ///
    /// </summary>
    public dynamic Body { get; set; }
}
