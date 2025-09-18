namespace SomeSandwich.Booking.Infrastructure.FirebaseClient.Dtos;

/// <summary>
/// Response from Firebase Cloud Messaging (FCM) when sending notifications.
/// </summary>
public class FcmResponseDto
{
    /// <summary>
    /// Is success or not.
    /// </summary>
    public int Success { get; set; }

    /// <summary>
    /// Is failure or not.
    /// </summary>
    public int Failure { get; set; }
}
