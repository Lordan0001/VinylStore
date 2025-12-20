using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Dto.User;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Users.Commands.SyncUser;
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

        public async Task HandleAsync(BasicDeliverEventArgs args)
        {
            using var scope = _scopeFactory.CreateScope();

            var json = Encoding.UTF8.GetString(args.Body.ToArray());
            Console.WriteLine($"[UserHandler] Received: {json}");

            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var userDto = JsonSerializer.Deserialize<UserDto>(json) ?? throw new InvalidOperationException("Invalid user payload");
            await mediator.Send(new SyncUserCommand(userDto));
        }
    }
}
