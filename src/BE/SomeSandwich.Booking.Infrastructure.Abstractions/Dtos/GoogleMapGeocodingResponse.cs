using Newtonsoft.Json;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

/// <summary>
///
/// </summary>
public class GoogleMapGeocodingResponse
{
    /// <summary>
    ///
    /// </summary>
    [JsonProperty("results")]
    public IEnumerable<CoordDetail> CoordDetail { get; set; } = new List<CoordDetail>();
}
