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

        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllOrdersAsync();
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetOrderByIdAsync(Guid id)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);

            if (order == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateOrderAsync(OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);

            await _orderRepository.CreateOrderAsync(order);

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> UpdateOrderAsync(Guid id, OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);

            var existing = await _orderRepository.GetOrderByIdAsync(id);

            if (existing == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            existing.Id = order.Id;


            await _orderRepository.UpdateOrderAsync(existing);

            return _mapper.Map<OrderDto>(existing);
        }

        public async Task<OrderDto> DeleteOrderAsync(Guid id)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);

            if (order == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            await _orderRepository.DeleteOrderAsync(id);

            return _mapper.Map<OrderDto>(order);
        }

    }
}
