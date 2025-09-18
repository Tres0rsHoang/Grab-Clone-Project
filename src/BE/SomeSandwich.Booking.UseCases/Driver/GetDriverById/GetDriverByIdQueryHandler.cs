using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Driver.GetDriverById;
internal class GetDriverByIdQueryHandler : IRequestHandler<GetDriverByIdQuery, DriverDetailDto>
{
    private readonly IAppDbContext appDbContext;
    private readonly IMapper mapper;

    public GetDriverByIdQueryHandler(IAppDbContext appDbContext, IMapper mapper)
    {
        this.appDbContext = appDbContext;
        this.mapper = mapper;
    }

    internal class GetDriverByIdQueryMappingProfile : Profile
    {
        public GetDriverByIdQueryMappingProfile()
        {
            CreateMap<Domain.Users.Driver, DriverDetailDto>()
                .ForMember(des => des.DriverId, opt
                => opt.MapFrom(src => src.UserId))
                .ForMember(des => des.FullName, opt
                    => opt.MapFrom(src => src.User == null ? "" : src.User.FullName))
                .ForMember(des => des.PhoneNumber, opt
                => opt.MapFrom(src => src.User == null ? "" : src.User.PhoneNumber));
        }
    }

    public async Task<DriverDetailDto> Handle(GetDriverByIdQuery request, CancellationToken cancellationToken)
    {
        var driver = await appDbContext.Drivers.GetAsync(d => d.UserId == request.DriverId, cancellationToken);

        return mapper.Map<DriverDetailDto>(driver);
    }
}
