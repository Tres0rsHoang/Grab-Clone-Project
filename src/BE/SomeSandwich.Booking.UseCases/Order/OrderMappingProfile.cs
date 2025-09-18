using AutoMapper;
using SomeSandwich.Booking.Domain.Geolocation;
using SomeSandwich.Booking.UseCases.Order.Common.Dtos;
using SomeSandwich.Booking.UseCases.Order.CreateOrder;
using SomeSandwich.Booking.UseCases.Order.SendOrder;

namespace SomeSandwich.Booking.UseCases.Order;

/// <summary>
/// Order mapping profile.
/// </summary>
public class OrderMappingProfile : Profile
{
    /// <summary>
    /// Constructor.
    /// </summary>
    public OrderMappingProfile()
    {
        CreateMap<CreateOrderByCustomerCommand, Domain.Order.Order>();
        CreateMap<Geolocation, GeolocationDto>();

        CreateMap<Domain.Order.Order, OrderSummaryDto>()
            .ForMember(des => des.CustomerName, opt
                => opt.MapFrom(src => src.Customer == null ? string.Empty : src.Customer.FullName));

        CreateMap<Domain.Order.Order, OrderCustomerSummaryDto>()
            .ForMember(des => des.CustomerName, opt
                => opt.MapFrom(src => src.Customer == null ? string.Empty : src.Customer.FullName))
            .ForMember(des => des.DriverName, opt
                => opt.MapFrom(src => src.Driver == null ? string.Empty : src.Driver.FullName))
            .ForMember(des => des.CarModel, opt
                => opt.MapFrom(src => src.Driver == null ? string.Empty :
                    src.Driver.Driver == null ? string.Empty :
                    src.Driver.Driver.CarModel))
            .ForMember(des => des.CarNumber, opt
                => opt.MapFrom(src => src.Driver == null ? string.Empty :
                    src.Driver.Driver == null ? string.Empty :
                    src.Driver.Driver.CarNumber))
            .ForMember(des => des.CarColor, opt
                => opt.MapFrom(src => src.Driver == null ? string.Empty :
                    src.Driver.Driver == null ? string.Empty :
                    src.Driver.Driver.CarColor))
            .ForMember(des => des.CustomerPhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));

        CreateMap<OrderCustomerSummaryDto, SendOrderToCustomerCommand>();
    }
}
