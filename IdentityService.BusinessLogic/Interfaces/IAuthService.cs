using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthTokensDto> Register(UserDto usertDto);
        public Task<AuthTokensDto> Login(LoginDto loginDto);
        public Task<AuthTokensDto> RefreshAccessToken(RefreshRequestDto refreshToken);


    }
}
