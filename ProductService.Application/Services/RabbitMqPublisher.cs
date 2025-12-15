using Microsoft.Extensions.Options;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;
using ProductService.Application.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace ProductService.Application.Services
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

            // очередь объявляем один раз при инициализации
            await _channel.QueueDeclareAsync(
                queue: _config.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            return _channel;
        }

        public async Task PublishAsync(OrderCreatedEvent message)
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
