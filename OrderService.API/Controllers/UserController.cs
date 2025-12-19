using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dto.User;
using OrderService.Application.Users.Commands.CreateUser;
using OrderService.Application.Users.Commands.DeleteUser;
using OrderService.Application.Users.Commands.UpdateUser;
using OrderService.Application.Users.Queries.GetAllUsers;
using OrderService.Application.Users.Queries.GetUserById;

namespace OrderService.API.Controllers
{
    [Route("api/user-info")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("users/{id:guid}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(), ct);
            return Ok(result);
        }

        [HttpPost("users")]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto userDto, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreateUserCommand(userDto), ct);
            return Ok(result);
        }

        [HttpPut("users/{id:guid}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, UpdateUserDto userDto, CancellationToken ct)
        {
            var result = await _mediator.Send(new UpdateUserCommand(id, userDto), ct);
            return Ok(result);
        }

        [HttpDelete("users/{id:guid}")]
        public async Task<ActionResult> DeleteUser(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new DeleteUserCommand(id), ct);
            return Ok(result);
        }
    }
}
