using OrderService.Application.Dto;

namespace OrderService.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto> GetOrderByIdAsync(Guid id);
        Task<OrderDto> CreateOrderAsync(OrderDto orderDto);
        Task<OrderDto> UpdateOrderAsync(Guid id, OrderDto orderDto);
        Task<OrderDto> DeleteOrderAsync(Guid id);

    }
}
