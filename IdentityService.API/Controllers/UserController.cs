using IdentityService.BusinessLogic.Dto;
using IdentityService.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<ActionResult<List<RequestUserDto>>> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return users;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users/{id}")]
        public async Task<ActionResult<RequestUserDto>> GetUserById(string id)
        {
            var users = await _userService.GetUserByIdAsync(id);
            return users;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("users")]
        public async Task<ActionResult<UserDto>> CreateUser(UserDto userDto)
        {
            var users = await _userService.CreateUserAsync(userDto);
            return users;
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("users")]
        public async Task<ActionResult<RequestUserDto>> UpdateUser(RequestUserDto userDto)
        {
            var users = await _userService.UpdateUserAsync(userDto);
            return users;
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{id}")]
        public async Task<ActionResult<string>> DeleteUserById(string id)
        {
            var users = await _userService.DeleteUserAsync(id);
            return users;
        }
    }
}
