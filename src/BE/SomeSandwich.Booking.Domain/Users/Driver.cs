using System.ComponentModel.DataAnnotations;

namespace SomeSandwich.Booking.Domain.Users;

/// <summary>
/// Driver info.
/// </summary>
public class Driver
{
    /// <summary>
    /// Driver info id.
    /// </summary>
    [Key]
    public int UserId { get; set; }

    /// <summary>
    /// User.
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Car model.
    /// </summary>
    public string CarModel { get; set; } = string.Empty;

    /// <summary>
    /// Car number.
    /// </summary>
    public string CarNumber { get; set; } = string.Empty;

    /// <summary>
    /// Car color.
    /// </summary>
    public string CarColor { get; set; } = string.Empty;

    /// <summary>
    /// Car photo.
    /// </summary>
    public string CarPhoto { get; set; } = string.Empty;

    /// <summary>
    /// Driver license.
    /// </summary>
    public string DriverLicense { get; set; } = string.Empty;

    /// <summary>
    /// Driver photo.
    /// </summary>
    public string DriverPhoto { get; set; } = string.Empty;

    /// <summary>
    /// Rating.
    /// </summary>
    public double? Rating { get; set; }

    /// <summary>
    /// Cancellation rate.
    /// </summary>
    public double? CancellationRate { get; set; }
}
