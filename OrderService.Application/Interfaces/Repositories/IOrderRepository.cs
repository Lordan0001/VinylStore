using OrderService.Domain.Models;

namespace OrderService.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order> GetOrderByIdAsync(Guid id);
        Task<Order> CreateOrderAsync(Order Order);
        Task<Order> UpdateOrderAsync(Order Order);
        Task<Order> DeleteOrderAsync(Guid id);
    }
}
