using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.Order;
using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public GetAllOrdersHandler(IOrderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<OrderDto>> Handle(GetAllOrdersQuery query, CancellationToken ct)
        {
            var orders = await _repo.GetAllOrdersAsync();
            return _mapper.Map<List<OrderDto>>(orders);
        }
    }
}
