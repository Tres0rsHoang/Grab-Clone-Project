using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SomeSandwich.Booking.Domain.Users;
using SomeSandwich.Booking.Infrastructure.Abstractions.Interfaces;
using SomeSandwich.Booking.UseCases.Driver.Common.Dtos;

namespace SomeSandwich.Booking.UseCases.Driver.CreateDriver;

/// <summary>
/// Handle for <see cref="CreateDriverCommand"/>
/// </summary>
public class CreateDriverCommandHandler : IRequestHandler<CreateDriverCommand, DriverSummaryDto>
{
    private readonly IMapper mapper;
    private readonly IAppDbContext appDbContext;
    private readonly UserManager<User> userManager;
    private readonly ILogger<CreateDriverCommandHandler> logger;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="appDbContext"></param>
    /// <param name="loggedUserAccessor"></param>
    /// <param name="logger"></param>
    public CreateDriverCommandHandler(IMapper mapper, IAppDbContext appDbContext,
        ILoggedUserAccessor loggedUserAccessor, ILogger<CreateDriverCommandHandler> logger,
        UserManager<User> userManager)
    {
        this.mapper = mapper;
        this.appDbContext = appDbContext;
        this.logger = logger;
        this.userManager = userManager;
    }

    public async Task<DriverSummaryDto> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await appDbContext.Database.BeginTransactionAsync(cancellationToken);
        logger.LogInformation("Begin transaction");

        try
        {
            var user = mapper.Map<User>(request);
            var result = await userManager.CreateAsync(user, request.Password);
            logger.LogInformation($"User creation result: {result}.");

            var driverInfo =
                mapper.Map<Domain.Users.Driver>(request, opt =>
                    opt.AfterMap((src, des) => { des.UserId = user.Id; }));
            await appDbContext.Drivers.AddAsync(driverInfo, cancellationToken);

            var driverResult = await appDbContext.Drivers.Where(e => e.UserId == user.Id)
                .FirstOrDefaultAsync(cancellationToken);
            logger.LogInformation($"Driver info creation result: {driverResult}.");


            await appDbContext.SaveChangesAsync(cancellationToken);
            await appDbContext.Database.CommitTransactionAsync(cancellationToken);
            logger.LogInformation("Commit transaction");

            var userResult = await appDbContext.Users
                .Include(e => e.Driver)
                .FirstOrDefaultAsync(e => e.Id == user.Id, cancellationToken);
            return mapper.Map<DriverSummaryDto>(driverResult);
        }
        catch (Exception e)
        {
            await appDbContext.Database.RollbackTransactionAsync(cancellationToken);
            logger.LogError(e, e.Message);
            throw;
        }
    }
}
