using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Models;

namespace OrderService.Application.Orders.Commands.SyncOrder
{
    public class SyncOrderHandler : IRequestHandler<SyncOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public SyncOrderHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<OrderDto> Handle(SyncOrderCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Order>(request.OrderDto);
            if (entity.VinylId == Guid.Empty)
                throw new BusinessRuleException("VinylId must not be empty");
            var created = await _repo.CreateOrderAsync(entity);

            return _mapper.Map<OrderDto>(created);
        }
    }
}
