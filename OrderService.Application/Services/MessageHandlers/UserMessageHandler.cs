using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Domain.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace OrderService.Application.Services.MessageHandlers
{
    public class UserMessageHandler : IQueueMessageHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public UserMessageHandler(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task HandleAsync(BasicDeliverEventArgs args, IChannel channel)
        {
            using var scope = _scopeFactory.CreateScope();

            try
            {
                var json = Encoding.UTF8.GetString(args.Body.ToArray());
                Console.WriteLine($"[UserHandler] Received: {json}");

                var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                var repo = scope.ServiceProvider.GetRequiredService<IUserRepository>();

                var userDto = JsonSerializer.Deserialize<RequestUserDto>(json);

                var user = mapper.Map<User>(userDto);
                await repo.CreateUserAsync(user);

                await channel.BasicAckAsync(args.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UserHandler] Error: {ex.Message}");
                await channel.BasicNackAsync(args.DeliveryTag, false, true);
            }
        }
    }
}
