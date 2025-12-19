using MediatR;
using OrderService.Application.Dto.Order;

namespace OrderService.Application.Orders.Queries.GetAllOrders
{
    public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;
}
