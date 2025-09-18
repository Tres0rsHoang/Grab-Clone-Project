using AutoMapper;
using MassTransit;
using MediatR;
using SomeSandwich.Booking.UseCases.Driver.GetDriverById;
using SomeSandwich.Booking.UseCases.Driver.SendDriverInfo;
using SomeSandwich.Booking.UseCases.Users.GetUserById;

namespace SomeSandwich.Booking.Customer.Consumers;

/// <summary>
/// Consumer for handling <see cref="DriverConfirmOrderConsumers"/>.
/// </summary>
public class DriverConfirmOrderConsumers : IConsumer<SendDriverInfoToCustomerCommand>
{
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    internal class DriverConfirmOrderConsumersProfile : Profile
    {
        public DriverConfirmOrderConsumersProfile()
        {
            CreateMap<DriverDetailDto, SendDriverInfoToCustomerCommand>();
        }
    }

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="mediator"></param>
    /// <param name="mapper"></param>
    public DriverConfirmOrderConsumers(IMediator mediator, IMapper mapper)
    {
        this.mediator = mediator;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<SendDriverInfoToCustomerCommand> context)
    {
        var driver = await mediator.Send(new GetDriverByIdQuery { DriverId = context.Message.DriverId });
        var sendDriverInfoToCustomerCommand = mapper.Map<SendDriverInfoToCustomerCommand>(driver);

        var user = await mediator.Send(new GetUserByIdQuery() { UserId = context.Message.CustomerId });
        sendDriverInfoToCustomerCommand.CustomerToken = user.FcmToken;


        await mediator.Send(sendDriverInfoToCustomerCommand);
    }
}
