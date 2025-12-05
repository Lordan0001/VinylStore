using IdentityService.BusinessLogic.Dto;
using IdentityService.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthTokensDto>> Register(UserDto dto)
        {
            return await _auth.RegisterAsync(dto);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthTokensDto>> Login(LoginDto dto)
        {
            return await _auth.LoginAsync(dto);
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthTokensDto>> Refresh(RefreshRequestDto token)
        {
            return await _auth.RefreshAccessTokenAsync(token);
        }
    }
}
