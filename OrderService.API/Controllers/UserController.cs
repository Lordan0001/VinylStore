using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Services;

namespace OrderService.API.Controllers
{
    [Route("api/user-info")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("users/{id:guid}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Ok(user);
        }

        [HttpGet("users")]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("users")]
        public async Task<ActionResult<UserDto>> CreateUser(UserDto userDto)
        {
            var createdOrder = await _userService.CreateUserAsync(userDto);
            return Ok(createdOrder);
        }

        [HttpPut("users/{id:guid}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, UserDto userDto)
        {
            var updatedOrder = await _userService.UpdateUserAsync(id, userDto);
            return Ok(updatedOrder);
        }

        [HttpDelete("users/{id:guid}")]
        public async Task<ActionResult> DeleteUser(Guid id)
        {
            var deletedUser = await _userService.DeleteUserAsync(id);
            return Ok(deletedUser);
        }
    }
}
