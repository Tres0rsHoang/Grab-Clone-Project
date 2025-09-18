using System.ComponentModel.DataAnnotations;
using MediatR;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.UseCases.Driver.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Driver.CreateDriver;

/// <summary>
/// Create driver command.
/// </summary>
public record CreateDriverCommand : IRequest<DriverSummaryDto>
{
    #region BasicInfo

    /// <inheritdoc cref="User.FirstName"/>
    [Required]
    required public string FirstName { get; set; } = string.Empty;

    /// <inheritdoc cref="User.LastName"/>
    [Required]
    public string LastName { get; set; } = string.Empty;

    /// <inheritdoc cref="User.Email"/>
    [Required]
    public string Email { get; set; } = string.Empty;

    /// <inheritdoc cref="User.PhoneNumber"/>
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="User.PasswordHash"/>
    [MaxLength(100)]
    [Required]
    required public string Password { get; set; }

    #endregion

    #region DriverInfo

    /// <inheritdoc cref="Driver.CarModel"/>
    [Required]
    public string CarModel { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarModel"/>
    [Required]
    public string CarNumber { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarColor"/>
    [Required]
    public string CarColor { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.CarPhoto"/>
    [Required]
    public string CarPhoto { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.DriverLicense"/>
    [Required]
    public string DriverLicense { get; set; } = string.Empty;

    /// <inheritdoc cref="Driver.DriverPhoto"/>
    [Required]
    public string DriverPhoto { get; set; } = string.Empty;

    #endregion
}
