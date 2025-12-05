using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthTokensDto> RegisterAsync(UserDto usertDto);
        public Task<AuthTokensDto> LoginAsync(LoginDto loginDto);
        public Task<AuthTokensDto> RefreshAccessTokenAsync(RefreshRequestDto refreshToken);


    }
}
