using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomeSandwich.Booking.Domain.Geolocation;

/// <summary>
/// Geolocation entity with longitude and latitude coordinates.
/// </summary>
public class Geolocation
{
    /// <summary>
    ///
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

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
