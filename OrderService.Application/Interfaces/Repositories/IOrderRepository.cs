using OrderService.Domain.Models;

namespace OrderService.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllOrders();
        Task<Order> GetOrderById(Guid id);
        Task<Order> CreateOrder(Order Order);
        Task<Order> UpdateOrder(Order Order);
        Task<Order> DeleteOrder(Guid id);
    }
}
