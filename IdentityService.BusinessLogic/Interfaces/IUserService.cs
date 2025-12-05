using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IUserService
    {
        public Task<RequestUserDto> GetUserByIdAsync(string id);
        public Task<List<RequestUserDto>> GetUsersAsync();
        public Task<UserDto> CreateUserAsync(UserDto usertDto);
        public Task<RequestUserDto> UpdateUserAsync(RequestUserDto usertDto);
        public Task<string> DeleteUserAsync(string id);
    }
}
