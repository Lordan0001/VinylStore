//using IdentityService.BusinessLogic.Options;
//using Microsoft.Extensions.Options;
//using RabbitMQ.Client;

//namespace IdentityService.BusinessLogic.Services
//{
//    public class RabbitMqInitializer : IAsyncDisposable
//    {
//        private readonly RabbitMqOptions _config;
//        private IConnection? _connection;
//        private IChannel? _channel;

//        public RabbitMqInitializer(IOptions<RabbitMqOptions> options)
//        {
//            _config = options.Value;
//        }

//        public async Task<IConnection> GetConnectionAsync()
//        {
//            if (_connection != null && _connection.IsOpen)
//                return _connection;

//            var factory = new ConnectionFactory
//            {
//                HostName = _config.HostName,
//                UserName = _config.UserName,
//                Password = _config.Password,
//                Port = _config.Port,
//            };

//            _connection = await factory.CreateConnectionAsync();
//            return _connection;
//        }

//        public async Task<IChannel> GetChannelAsync()
//        {
//            if (_channel != null && _channel.IsOpen)
//                return _channel;

//            var connection = await GetConnectionAsync();
//            _channel = await connection.CreateChannelAsync();

//            // declare queues
//            await _channel.QueueDeclareAsync(_config.OrderQueue, true, false, false, null);
//            await _channel.QueueDeclareAsync(_config.UserQueue, true, false, false, null);

//            return _channel;
//        }

//        public async ValueTask DisposeAsync()
//        {
//            if (_channel != null)
//            {
//                await _channel.CloseAsync();
//                _channel.Dispose();
//            }

//            if (_connection != null)
//            {
//                await _connection.CloseAsync();
//                _connection.Dispose();

//            }
//        }
//    }
//}
