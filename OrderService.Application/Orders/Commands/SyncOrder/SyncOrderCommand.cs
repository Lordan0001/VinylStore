using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Commands.SyncOrder
{
    public record SyncOrderCommand(OrderDto OrderDto) : IRequest<OrderDto>;
}
