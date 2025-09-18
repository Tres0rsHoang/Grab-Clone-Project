using AutoMapper;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.UseCases.Driver.Common.Dtos;
using SomeSandwich.Booking.UseCases.Driver.CreateDriver;

namespace SomeSandwich.Booking.UseCases.Driver;

/// <summary>
/// Driver mapping profile.
/// </summary>
public class DriverMappingProfile : Profile
{
    public DriverMappingProfile()
    {
        CreateMap<CreateDriverCommand, DriveInfo>();
        CreateMap<DriveInfo, DriverSummaryDto>();
        CreateMap<User, DriverSummaryDto>();
    }
}
