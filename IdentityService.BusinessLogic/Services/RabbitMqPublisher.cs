using IdentityService.BusinessLogic.Dto;
using IdentityService.BusinessLogic.Interfaces;
using IdentityService.BusinessLogic.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace IdentityService.BusinessLogic.Services
{

    public class RabbitMqPublisher : IRabbitMqPublisher, IAsyncDisposable
    {
        private readonly RabbitMqOptions _config;
        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitMqPublisher(IOptions<RabbitMqOptions> options)
        {
            _config = options.Value;
        }

        private async Task<IChannel> GetChannelAsync()
        {
            if (_channel != null)
                return _channel;

            var factory = new ConnectionFactory()
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            var dlxName = $"{_config.QueueName}-dlx";
            var dlqName = $"{_config.QueueName}.dlq";

            // Dead Letter Exchange
            await _channel.ExchangeDeclareAsync(dlxName, ExchangeType.Direct, durable: true);

            // Основная очередь с DLQ
            await _channel.QueueDeclareAsync(
                queue: _config.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object?>
                {
                    { "x-dead-letter-exchange", dlxName },
                    { "x-dead-letter-routing-key", dlqName }
                });

            // Dead Letter Queue
            await _channel.QueueDeclareAsync(
                queue: dlqName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            await _channel.QueueBindAsync(dlqName, dlxName, dlqName);

            return _channel;
        }

        public async Task PublishAsync(RequestUserDto message)
        {
            var channel = await GetChannelAsync();

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            var props = new BasicProperties()
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent,
            };

            await channel.BasicPublishAsync<BasicProperties>(
                exchange: "",
                routingKey: _config.QueueName,
                mandatory: false,
                basicProperties: props,
                body: body);
        }

        public async ValueTask DisposeAsync()
        {
            if (_channel != null)
            {
                await _channel.CloseAsync();
                await _channel.DisposeAsync();
            }

            if (_connection != null)
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
            }
        }
    }


}
