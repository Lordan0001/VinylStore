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
            await _orderChannel.BasicQosAsync(0, 1, false);
            await DeclareQueueWithDlq(_orderChannel, _config.OrderQueue, stoppingToken);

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
                    await _orderChannel.BasicNackAsync(args.DeliveryTag, false, false); 
                }
            };
            await _orderChannel.BasicConsumeAsync(_config.OrderQueue, false, orderConsumer);

            // USER channel
            _userChannel = await _connection.CreateChannelAsync();
            await _userChannel.BasicQosAsync(0, 1, false);
            await DeclareQueueWithDlq(_userChannel, _config.UserQueue, stoppingToken);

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
                    await _userChannel.BasicNackAsync(args.DeliveryTag, false, false);
                }
            };
            await _userChannel.BasicConsumeAsync(_config.UserQueue, false, userConsumer);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task DeclareQueueWithDlq(IChannel channel, string mainQueue, CancellationToken token)
        {
            var dlxName = $"{mainQueue}-dlx";
            var dlqName = $"{mainQueue}.dlq";

            await channel.ExchangeDeclareAsync(dlxName, ExchangeType.Direct, durable: true);

            await channel.QueueDeclareAsync(
                queue: mainQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object?>
                {
                    { "x-dead-letter-exchange", dlxName },
                    { "x-dead-letter-routing-key", dlqName }
                },
                cancellationToken: token
            );

            await channel.QueueDeclareAsync(
                queue: dlqName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: token
            );

            await channel.QueueBindAsync(dlqName, dlxName, dlqName);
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