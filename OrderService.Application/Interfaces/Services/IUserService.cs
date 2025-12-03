using OrderService.Application.Dto;

namespace OrderService.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<UserDto> CreateUserAsync(UserDto user);
        Task<UserDto> UpdateUserAsync(Guid id, UserDto user);
        Task<UserDto> DeleteUserAsync(Guid id);
    }
}
