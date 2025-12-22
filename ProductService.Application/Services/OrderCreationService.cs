using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;

namespace ProductService.Application.Services
{
    public class OrderCreationService : IOrderCreationService
    {
        private readonly IVinylRepository _vinylRepo;
        private readonly IStockRepository _stockRepo;
        private readonly IRabbitMqPublisher _publisher;
        private readonly IMapper _mapper;

        public OrderCreationService(IVinylRepository vinylRepo, IStockRepository stockRepo,
            IRabbitMqPublisher publisher, IMapper mapper)
        {
            _vinylRepo = vinylRepo;
            _stockRepo = stockRepo;
            _publisher = publisher;
            _mapper = mapper;
        }

        public async Task<string> CreateOrderAsync(CreateOrderRequestDto dto)
        {
            var vinyl = await _vinylRepo.GetVinylByIdAsync(dto.VinylId)
                ?? throw new NotFoundException("Vinyl", dto.VinylId);

            if (dto.Quantity <= 0)
                throw new BusinessRuleException("Quantity must be greater than 0");

            var stock = await _stockRepo.GetByVinylIdAsync(dto.VinylId)
                ?? throw new NotFoundException("Stock", dto.VinylId);

            if (stock.Quantity < dto.Quantity)
                throw new BusinessRuleException("Not enough stock to fulfill the order");

            stock.Quantity -= dto.Quantity;
            await _stockRepo.UpdateStockAsync(stock);

            var orderId = Guid.NewGuid();
            var orderEvent = _mapper.Map<OrderCreatedEvent>(dto);
            orderEvent.Id = orderId;
            orderEvent.UnitPrice = vinyl.Price;

            await _publisher.PublishAsync(orderEvent);

            return "Order send to RabbitMQ id: " + orderId;
        }
    }
}
