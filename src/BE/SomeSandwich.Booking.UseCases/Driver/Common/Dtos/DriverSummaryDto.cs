using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.UseCases.Driver.Common.Dtos;

/// <summary>
/// Driver summary dto.
/// </summary>
public class DriverSummaryDto
{
    /// <inheritdoc cref="Driver.UserId"/>
    public int UserId { get; set; }

    /// <inheritdoc cref="Driver.CarModel"/>
    public string CarModel { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarNumber"/>
    public string CarNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarColor"/>
    public string CarColor { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarPhoto"/>
    public string CarPhoto { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.DriverLicense"/>
    public string DriverLicense { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.DriverPhoto"/>
    public string DriverPhoto { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.Rating"/>
    public double Rating { get; set; }

    /// <inheritdoc cref="Driver.CancellationRate"/>
    public double CancellationRate { get; set; }
}
