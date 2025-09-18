using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Saritasa.Tools.EFCore;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.UseCases.Users.GetUserByPhoneNumber;

/// <summary>
/// Handler for <see cref="GetUserByPhoneNumberQuery" />.
/// </summary>
internal class GetUserByPhoneNumberQueryHandler : IRequestHandler<GetUserByPhoneNumberQuery, UserDetailsDto?>
{
    private readonly IAppDbContext dbContext;
    private readonly IMapper mapper;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="dbContext"></param>
    /// <param name="mapper"></param>
    public GetUserByPhoneNumberQueryHandler(IAppDbContext dbContext, IMapper mapper)
    {
        this.dbContext = dbContext;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<UserDetailsDto?> Handle(GetUserByPhoneNumberQuery request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken);

        return user is null ? null : mapper.Map<UserDetailsDto>(user);
    }
}
