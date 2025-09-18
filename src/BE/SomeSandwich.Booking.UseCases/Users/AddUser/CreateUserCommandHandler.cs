using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Saritasa.Tools.Domain.Exceptions;
using SomeSandwich.Booking.Domain.Users;

namespace SomeSandwich.Booking.UseCases.Users.AddUser;

/// <summary>
/// Handler for the <see cref="CreateUserCommand"/> to create a new user.
/// </summary>
internal class CreateUserCommandHandler : IRequestHandler<CreateUserCommand>
{
    private readonly ILogger<CreateUserCommandHandler> logger;
    private readonly UserManager<User> userManager;
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateUserCommandHandler"/> class.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    /// <param name="userManager">The UserManager for managing user accounts.</param>
    /// <param name="mapper">Automapper instance.</param>
    public CreateUserCommandHandler(ILogger<CreateUserCommandHandler> logger, UserManager<User> userManager,
        IMapper mapper)
    {
        this.logger = logger;
        this.userManager = userManager;
        this.mapper = mapper;
    }

    /// <summary>
    /// Handles the <see cref="CreateUserCommand"/> to create a new user.
    /// </summary>
    /// <param name="command">The <see cref="CreateUserCommand"/> containing user information.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    public async Task Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = mapper.Map<User>(command);

        var result = await userManager.CreateAsync(user, command.Password);

        logger.LogInformation($"User creation result: {result}.");

        if (result.Succeeded)
        {
            logger.LogInformation($"User id: {user.Id}.");
        }
        else
        {
            throw new ValidationException(
                new Dictionary<string, ICollection<string>>()
                {
                    { "Password", result.Errors.Select(e => e.Description).ToList() }
                });
        }
    }
}
