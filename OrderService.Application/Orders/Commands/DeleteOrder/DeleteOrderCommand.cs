using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Commands.DeleteOrder
{
    public record DeleteOrderCommand(Guid Id) : IRequest<OrderDto>;
}
