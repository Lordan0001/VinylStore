/*using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Domain.Models;

namespace OrderService.Application.Services
{
    public class UserMessageHandler : IMessageHandler<UserDto>, IMessageHandler
    {
        public async Task HandleAsync(UserDto dto, IServiceProvider scope, CancellationToken token)
        {
            var mapper = scope.GetRequiredService<IMapper>();
            var repo = scope.GetRequiredService<IUserRepository>();

            var user = mapper.Map<User>(dto);
            await repo.CreateUserAsync(user);
        }
    }
}
*/