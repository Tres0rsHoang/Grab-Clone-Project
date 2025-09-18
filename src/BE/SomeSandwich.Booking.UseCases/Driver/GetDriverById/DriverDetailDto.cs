using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomeSandwich.Booking.UseCases.Driver.GetDriverById;

/// <summary>
/// Driver dto
/// </summary>
public class DriverDetailDto
{
    /// <summary>
    /// Driver id.
    /// </summary>
    public int DriverId { get; set; }

    /// <summary>
    /// Full name of the driver.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// phone number of the driver.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Car number.
    /// </summary>
    public string CarNumber { get; set; } = string.Empty;

    /// <summary>
    /// Car model.
    /// </summary>
    public string CarModel { get; set; } = string.Empty;

    /// <summary>
    /// Car color.
    /// </summary>
    public string CarColor { get; set; } = string.Empty;
}
