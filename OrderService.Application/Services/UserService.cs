using MapsterMapper;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Domain.Models;

namespace OrderService.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                throw new KeyNotFoundException($"User with id {id} not found.");

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);

            await _userRepository.CreateUserAsync(user);

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> UpdateUserAsync(Guid id, UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);

            var existing = await _userRepository.GetUserByIdAsync(id);

            if (existing == null)
                throw new KeyNotFoundException($"User with id {id} not found.");

            existing.Id = user.Id;


            await _userRepository.UpdateUserAsync(existing);

            return _mapper.Map<UserDto>(existing);
        }

        public async Task<UserDto> DeleteUserAsync(Guid id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                throw new KeyNotFoundException($"User with id {id} not found.");

            await _userRepository.DeleteUserAsync(id);

            return _mapper.Map<UserDto>(user);
        }
    }
}
