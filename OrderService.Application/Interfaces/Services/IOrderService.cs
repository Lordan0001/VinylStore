using OrderService.Application.Dto;

namespace OrderService.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAllOrders();
        Task<OrderDto> GetOrderById(Guid id);
        Task<OrderDto> CreateOrder(OrderDto orderDto);
        Task<OrderDto> UpdateOrder(Guid id, OrderDto orderDto);
        Task<OrderDto> DeleteOrder(Guid id);

    }
}
