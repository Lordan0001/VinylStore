using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Orders.Commands.UpdateOrder
{
    public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public UpdateOrderHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<OrderDto> Handle(UpdateOrderCommand cmd, CancellationToken ct)
        {
            var existing = await _repo.GetOrderByIdAsync(cmd.Id)
                          ?? throw new NotFoundException("Order", cmd.Id);

            existing.Quantity = cmd.Order.Quantity;            //new "safer" aproach
            existing.UnitPrice = cmd.Order.UnitPrice;
            existing.VinylId = cmd.Order.VinylId;
            
            var updated = await _repo.UpdateOrderAsync(existing);
            return _mapper.Map<OrderDto>(updated);
        }
    }
}
