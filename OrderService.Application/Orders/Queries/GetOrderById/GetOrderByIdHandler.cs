using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public GetOrderByIdHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery query, CancellationToken ct)
        {
            var order = await _repo.GetOrderByIdAsync(query.Id)
                         ?? throw new NotFoundException("Order", query.Id);

            return _mapper.Map<OrderDto>(order);
        }
    }
}
