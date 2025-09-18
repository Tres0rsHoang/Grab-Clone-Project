using AutoMapper;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.UseCases.Users.AddUser;
using SomeSandwich.Booking.UseCases.Users.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Users;

/// <summary>
/// User mapping profile.
/// </summary>
public class UserMappingProfile : Profile
{
    /// <summary>
    /// Constructor.
    /// </summary>
    public UserMappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<CreateUserCommand, User>()
            .ForMember(des => des.UserName, opt
                => opt.MapFrom(src => src.Email));
    }
}
