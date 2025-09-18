using System.ComponentModel.DataAnnotations;

namespace SomeSandwich.Booking.UseCases.Order.Common.Dtos;

/// <summary>
/// 
/// </summary>
public class GeolocationDto
{
    /// <summary>
    /// Location associated with this geolocation.
    /// </summary>
    [MaxLength(128)]
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Longitude coordinate of the geolocation.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Latitude coordinate of the geolocation.
    /// </summary>
    public double Latitude { get; set; }
}
