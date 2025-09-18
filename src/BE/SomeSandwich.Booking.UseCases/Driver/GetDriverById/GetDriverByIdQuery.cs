using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace SomeSandwich.Booking.UseCases.Driver.GetDriverById;

/// <summary>
/// Get driver details by identifier.
/// </summary>
public class GetDriverByIdQuery : IRequest<DriverDetailDto>
{
    /// <summary>
    /// Driver id.
    /// </summary>
    public int DriverId { get; init; }
}
