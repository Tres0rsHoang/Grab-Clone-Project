using Newtonsoft.Json;

namespace SomeSandwich.Booking.Infrastructure.Abstractions.Dtos;

/// <summary>
/// Weather API current weather response
/// </summary>
public class WeatherApiCurrentWeatherResponse
{
    /// <summary>
    /// Weather current
    /// </summary>
    [JsonProperty("current")]
    public WeatherApiCurrent Current { get; set; }
}

public class WeatherApiCurrent
{
    /// <summary>
    /// Temperature in Celsius
    /// </summary>
    [JsonProperty("temp_c")]
    public decimal Temperature { get; set; }

    /// <summary>
    /// Weather condition
    /// </summary>
    [JsonProperty("condition")]
    public WeatherApiCondition Condition { get; set; }
}

/// <summary>
/// Weather condition
/// </summary>
public class WeatherApiCondition
{
    /// <summary>
    /// Weather condition text
    /// </summary>
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Weather condition unique code.
    /// </summary>
    [JsonProperty("code")]
    public int Code { get; set; }
}
