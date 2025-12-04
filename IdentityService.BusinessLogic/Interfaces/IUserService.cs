using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IUserService
    {
        public Task<RequestUserDto> GetUserById(string id);
        public Task<List<RequestUserDto>> GetUsers();
        public Task<UserDto> CreateUser(UserDto usertDto);
        public Task<RequestUserDto> UpdateUser(RequestUserDto usertDto);
        public Task<string> DeleteUser(string id);
    }
}
