namespace SomeSandwich.Booking.UseCases.Location.Common.Dtos;

/// <summary>
/// Dto for location.
/// </summary>
public class LocationDto
{
    /// <summary>
    /// Longitude coordinate of the geolocation.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Latitude coordinate of the geolocation.
    /// </summary>
    public double Latitude { get; set; }
}
