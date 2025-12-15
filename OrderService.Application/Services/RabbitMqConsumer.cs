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
        private IChannel? _orderChannel;
        private IChannel? _userChannel;

        public RabbitMqConsumer(
            IOptions<RabbitMqOptions> options,
            OrderMessageHandler orderHandler,
            UserMessageHandler userHandler)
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

            // ORDERS channel
            _orderChannel = await _connection.CreateChannelAsync();
            await _orderChannel.BasicQosAsync(0, 1, false); // prefetch = 1
            await DeclareQueue(_orderChannel, _config.OrderQueue, stoppingToken);

            var orderConsumer = new AsyncEventingBasicConsumer(_orderChannel);
            orderConsumer.ReceivedAsync += async (_, args) =>
            {
                try
                {
                    await _orderHandler.HandleAsync(args);
                    await _orderChannel.BasicAckAsync(args.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[OrderConsumer] Error: {ex.Message}");
                    await _orderChannel.BasicNackAsync(args.DeliveryTag, false, true);
                }
            };
            await _orderChannel.BasicConsumeAsync(_config.OrderQueue, false, orderConsumer);

            // USER channel
            _userChannel = await _connection.CreateChannelAsync();
            await _userChannel.BasicQosAsync(0, 1, false);
            await DeclareQueue(_userChannel, _config.UserQueue, stoppingToken);

            var userConsumer = new AsyncEventingBasicConsumer(_userChannel);
            userConsumer.ReceivedAsync += async (_, args) =>
            {
                try
                {
                    await _userHandler.HandleAsync(args);
                    await _userChannel.BasicAckAsync(args.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[UserConsumer] Error: {ex.Message}");
                    await _userChannel.BasicNackAsync(args.DeliveryTag, false, true);
                }
            };
            await _userChannel.BasicConsumeAsync(_config.UserQueue, false, userConsumer);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task DeclareQueue(IChannel channel, string name, CancellationToken token)
        {
            await channel.QueueDeclareAsync(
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
            _orderChannel?.Dispose();
            _userChannel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }


}