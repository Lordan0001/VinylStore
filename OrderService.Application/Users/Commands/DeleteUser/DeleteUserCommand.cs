using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(Guid Id) : IRequest<UserDto>;
}
