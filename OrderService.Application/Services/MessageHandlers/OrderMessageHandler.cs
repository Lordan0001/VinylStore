using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Dto.Order;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Orders.Commands.SyncOrder;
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

            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = JsonSerializer.Deserialize<OrderDto>(json) ?? throw new InvalidOperationException("Invalid order payload");
            await mediator.Send(new SyncOrderCommand(dto));
        }
    }
}
