using MassTransit;
using SomeSandwich.Booking.UseCases.Driver.Common.BookingDriverCommand;

namespace SomeSandwich.Booking.Driver.Consumers;

public class BookingDriverFaultConsumer : IConsumer<Fault<BookingDriverCommand>>
{
    public async Task Consume(ConsumeContext<Fault<BookingDriverCommand>> context)
    {
        Console.WriteLine(context.Message);
    }
}
