using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync(OrderCreatedEvent message);
    }
}
