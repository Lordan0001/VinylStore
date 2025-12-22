using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Orders.Commands.DeleteOrder
{
    public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public DeleteOrderHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<OrderDto> Handle(DeleteOrderCommand cmd, CancellationToken ct)
        {
            var existing = await _repo.GetOrderByIdAsync(cmd.Id)
                         ?? throw new NotFoundException("Order", cmd.Id);

            await _repo.DeleteOrderAsync(cmd.Id);
            return _mapper.Map<OrderDto>(existing);
        }
    }
}
