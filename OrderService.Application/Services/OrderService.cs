using MapsterMapper;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Domain.Models;

namespace OrderService.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<List<OrderDto>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetOrderById(Guid id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateOrder(OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);

            await _orderRepository.CreateOrder(order);

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> UpdateOrder(Guid id, OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);

            var existing = await _orderRepository.GetOrderById(id);

            if (existing == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            existing.Id = order.Id;
            

            await _orderRepository.UpdateOrder(existing);

            return _mapper.Map<OrderDto>(existing);
        }

        public async Task<OrderDto> DeleteOrder(Guid id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            await _orderRepository.DeleteOrder(id);

            return _mapper.Map<OrderDto>(order);
        }

    }
}
