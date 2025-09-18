using Newtonsoft.Json;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

/// <summary>
///
/// </summary>
public class GeometryDetail
{
    /// <summary>
    ///
    /// </summary>
    [JsonProperty("location")]
    public LocationDetail LocationDetail { get; set; } = new();
}
