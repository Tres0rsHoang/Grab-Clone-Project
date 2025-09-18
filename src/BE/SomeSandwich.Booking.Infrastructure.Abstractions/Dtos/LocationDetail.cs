using Newtonsoft.Json;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

/// <summary>
/// Geographic coordinates for latitude and longitude.
/// </summary>
public class LocationDetail
{
    /// <summary>
    /// Latitude coordinate.
    /// </summary>
    [JsonProperty("lat")]
    public decimal Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate.
    /// </summary>
    [JsonProperty("lng")]
    public decimal Longtitude { get; set; }
}
