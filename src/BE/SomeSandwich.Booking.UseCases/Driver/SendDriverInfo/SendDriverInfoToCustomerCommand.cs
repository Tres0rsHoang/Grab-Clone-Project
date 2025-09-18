using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace SomeSandwich.Booking.UseCases.Driver.SendDriverInfo;

/// <summary>
/// Send driver accepted order info to customer.
/// </summary>
public class SendDriverInfoToCustomerCommand : IRequest
{
    /// <summary>
    /// Customer id.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Driver id.
    /// </summary>
    public int DriverId { get; set; }

    /// <summary>
    /// Customer token.
    /// </summary>
    public string CustomerToken { get; set; } = string.Empty;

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
