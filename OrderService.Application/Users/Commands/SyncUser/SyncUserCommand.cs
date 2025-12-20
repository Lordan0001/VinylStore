using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Commands.SyncUser
{
    public record SyncUserCommand(UserDto User) : IRequest<UserDto>;
}
