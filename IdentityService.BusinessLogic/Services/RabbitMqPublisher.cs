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

        public RabbitMqPublisher(IOptions<RabbitMqOptions> options)
        {
            _config = options.Value;
        }

        private async Task<IConnection> GetConnectionAsync()
        {
            if (_connection != null)
                return _connection;

            var factory = new ConnectionFactory()
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            _connection = await factory.CreateConnectionAsync();
            return _connection;
        }

        public async Task PublishAsync(RequestUserDto message)
        {
            var connection = await GetConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: _config.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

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
            if (_connection != null)
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
            }
        }
    
    }
}
