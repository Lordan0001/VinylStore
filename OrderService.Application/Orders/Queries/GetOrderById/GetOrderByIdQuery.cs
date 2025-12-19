using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
}
