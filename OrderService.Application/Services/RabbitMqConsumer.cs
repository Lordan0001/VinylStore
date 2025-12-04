using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Options;
using OrderService.Application.Services.MessageHandlers;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrderService.Application.Services
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly RabbitMqOptions _config;
        private readonly IQueueMessageHandler _orderHandler;
        private readonly IQueueMessageHandler _userHandler;

        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitMqConsumer(IOptions<RabbitMqOptions> options, OrderMessageHandler orderHandler, UserMessageHandler userHandler)
        {
            _config = options.Value;
            _orderHandler = orderHandler;
            _userHandler = userHandler;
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

            await DeclareQueue(_config.OrderQueue, stoppingToken);
            await DeclareQueue(_config.UserQueue, stoppingToken);

            // CONSUMER 1 — ORDERS
            var orderConsumer = new AsyncEventingBasicConsumer(_channel);
            orderConsumer.ReceivedAsync += async (_, args) =>
            {
                await _orderHandler.HandleAsync(args, _channel);
            };

            // CONSUMER 2 — USER 
            var userConsumer = new AsyncEventingBasicConsumer(_channel);
            userConsumer.ReceivedAsync += async (_, args) =>
            {
                await _userHandler.HandleAsync(args, _channel);
            };

            await _channel.BasicConsumeAsync(_config.OrderQueue, false, orderConsumer);
            await _channel.BasicConsumeAsync(_config.UserQueue, false, userConsumer);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task DeclareQueue(string name, CancellationToken token)
        {
            await _channel!.QueueDeclareAsync(
                queue: name,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: token
            );
        }

        public override void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}