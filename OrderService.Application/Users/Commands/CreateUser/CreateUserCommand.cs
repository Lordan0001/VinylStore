using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Commands.CreateUser
{
    public record CreateUserCommand(CreateUserDto User) : IRequest<UserDto>;
}
