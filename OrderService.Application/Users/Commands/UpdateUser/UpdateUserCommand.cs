using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Commands.UpdateUser
{
    public record UpdateUserCommand(Guid Id, UpdateUserDto User) : IRequest<UserDto>;
}
