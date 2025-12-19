using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Dto.Order;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Domain.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace OrderService.Application.Services.MessageHandlers
{
    public class OrderMessageHandler : IQueueMessageHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public OrderMessageHandler(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task HandleAsync(BasicDeliverEventArgs args)
        {
            using var scope = _scopeFactory.CreateScope();

            var json = Encoding.UTF8.GetString(args.Body.ToArray());
            Console.WriteLine($"[OrderHandler] Received: {json}");

            var repo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
            var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

            var dto = JsonSerializer.Deserialize<OrderDto>(json);
            var order = mapper.Map<Order>(dto);
            await repo.CreateOrderAsync(order);
        }
    }
}
