using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Commands.UpdateOrder
{
    public record UpdateOrderCommand(Guid Id, UpdateOrderDto Order) : IRequest<OrderDto>;
}
