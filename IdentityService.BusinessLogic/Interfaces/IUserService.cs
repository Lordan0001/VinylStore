using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IUserService
    {
        public Task<UserDto> GetUserById(string id);
        public Task<List<UserDto>> GetUsers();
        public Task<UserDto> CreateUser(UserDto usertDto);
        public Task<UserDto> UpdateUser(UserDto usertDto);
        public Task<UserDto> DeleteUser(string id);
    }
}
