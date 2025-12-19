using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public record CreateOrderCommand(CreateOrderDto Order) : IRequest<OrderDto>;
}
