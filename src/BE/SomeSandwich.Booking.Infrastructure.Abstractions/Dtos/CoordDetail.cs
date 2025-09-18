using Newtonsoft.Json;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

/// <summary>
/// Detailed geographic information, including a formatted address and geometry details.
/// </summary>
public class CoordDetail
{
    /// <summary>
    /// Address associated with the geographic coordinates.
    /// </summary>
    [JsonProperty("formatted_address")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Geometry details for the geographic coordinates.
    /// </summary>
    [JsonProperty("geometry")]
    public GeometryDetail GeometryDetail { get; set; } = new();
}
