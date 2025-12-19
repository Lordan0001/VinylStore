using Mapster;
using OrderService.Application.Dto.Order;
using OrderService.Application.Dto.User;
using OrderService.Domain.Models;

namespace OrderService.Application.Mapping
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Order, OrderDto>().TwoWays();
            config.NewConfig<Order, CreateOrderDto>().TwoWays();
            config.NewConfig<Order, UpdateOrderDto>().TwoWays();

            config.NewConfig<User, UserDto>().TwoWays();


        }
    }
}
