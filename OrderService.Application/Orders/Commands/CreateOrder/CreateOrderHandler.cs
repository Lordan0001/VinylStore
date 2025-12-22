using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Models;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public CreateOrderHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand cmd, CancellationToken ct)
        {
            var entity = _mapper.Map<Order>(cmd.Order);
            var created = await _repo.CreateOrderAsync(entity);

            return _mapper.Map<OrderDto>(created);
        }
    }
}
