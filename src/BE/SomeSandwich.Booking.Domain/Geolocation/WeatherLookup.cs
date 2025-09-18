using System.ComponentModel.DataAnnotations;

namespace SomeSandwich.Booking.Domain.Geolocation;

/// <summary>
/// Weather condition.
/// </summary>
public class WeatherLookup
{
    /// <summary>
    /// Weather condition unique code
    /// </summary>
    [Key]
    public int Code { get; set; }

    /// <summary>
    /// Weather condition text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Weather condition group
    /// </summary>
    public int Group { get; set; }
}
