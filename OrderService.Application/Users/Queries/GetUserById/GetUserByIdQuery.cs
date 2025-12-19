using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Queries.GetUserById
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;
}
