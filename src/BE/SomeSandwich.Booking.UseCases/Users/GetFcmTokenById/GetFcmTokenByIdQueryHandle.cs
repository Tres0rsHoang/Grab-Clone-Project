using AutoMapper;
using MediatR;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;

namespace SomeSandwich.Booking.UseCases.Users.GetFcmTokenById;

/// <summary>
/// Handler for <see cref="GetFcmTokenByIdQuery" />.
/// </summary>
public class GetFcmTokenByIdQueryHandle : IRequestHandler<GetFcmTokenByIdQuery, UserFcmTokenDto>
{
    private readonly IAppDbContext dbContext;
    private readonly IMapper mapper;

    internal class GetFcmTokenByIdQueryMappingProfile : Profile
    {
        public GetFcmTokenByIdQueryMappingProfile()
        {
            CreateMap<User, UserFcmTokenDto>();
        }
    }

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="dbContext"></param>
    /// <param name="mapper"></param>
    public GetFcmTokenByIdQueryHandle(IAppDbContext dbContext, IMapper mapper)
    {
        this.dbContext = dbContext;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<UserFcmTokenDto> Handle(GetFcmTokenByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.GetAsync(u => u.Id == request.UserId, cancellationToken);

        return mapper.Map<UserFcmTokenDto>(user);
    }
}
