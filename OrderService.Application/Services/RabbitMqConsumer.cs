using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Options;
using OrderService.Domain.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace OrderService.Application.Services
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly RabbitMqOptions _config;
        private readonly IServiceScopeFactory _scopeFactory;
        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitMqConsumer(IOptions<RabbitMqOptions> options, IServiceScopeFactory scopeFactory)
        {
            _config = options.Value;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            await _channel.QueueDeclareAsync(
                queue: _config.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken
            );

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                using var scope = _scopeFactory.CreateScope();

                try
                {
                    var json = Encoding.UTF8.GetString(args.Body.ToArray());
                    Console.WriteLine($"[Consumer] Received: {json}");

                    var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                    var repo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

                    var dto = JsonSerializer.Deserialize<OrderDto>(json);
                    var order = mapper.Map<Order>(dto);

                    await repo.CreateOrder(order);

                    await _channel.BasicAckAsync(args.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Consumer] Error: {ex.Message}");
                    await _channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: true);
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _config.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken
            );

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        public override void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}
