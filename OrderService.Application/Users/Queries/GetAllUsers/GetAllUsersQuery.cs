using MediatR;
using OrderService.Application.Dto.User;

namespace OrderService.Application.Users.Queries.GetAllUsers
{
    public record GetAllUsersQuery() : IRequest<List<UserDto>>;
}
