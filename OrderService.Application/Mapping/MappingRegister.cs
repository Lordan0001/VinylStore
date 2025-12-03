using Mapster;
using OrderService.Application.Dto;
using OrderService.Domain.Models;

namespace OrderService.Application.Mapping
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Order, OrderDto>();
            config.NewConfig<OrderDto, Order>();

            config.NewConfig<UserDto, User>();
            config.NewConfig<User, UserDto>();


        }
    }
}
