using IdentityService.BusinessLogic.Dto;
using IdentityService.BusinessLogic.Exceptions;
using IdentityService.BusinessLogic.Interfaces;
using IdentityService.DataAccess.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IRabbitMqPublisher _rabbitMqPublisher;
        public UserService(UserManager<ApplicationUser> userManager, IMapper mapper, IRabbitMqPublisher rabbitMqPublisher)
        {
            _userManager = userManager;
            _mapper = mapper;
            _rabbitMqPublisher = rabbitMqPublisher;
        }

        public async Task<List<RequestUserDto>> GetUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            return _mapper.Map<List<RequestUserDto>>(users);
        }

        public async Task<RequestUserDto> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id)
                ?? throw new NotFoundException(UserErrorMessages.UserNotFound(id));

            return _mapper.Map<RequestUserDto>(user);
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = _mapper.Map<ApplicationUser>(userDto);
            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
                throw new ValidationException(UserErrorMessages.FailedToCreateUser(
                    string.Join("; ", result.Errors.Select(e => e.Description))));

            var requestUserDto = _mapper.Map<RequestUserDto>(user);
            await _rabbitMqPublisher.PublishAsync(requestUserDto);//push to rabbit

            return _mapper.Map<UserDto>(user);
        }

        public async Task<RequestUserDto> UpdateUserAsync(RequestUserDto userDto)
        {
            var existingUser = await _userManager.FindByIdAsync(userDto.Id.ToString())
                  ?? throw new NotFoundException(UserErrorMessages.UserUpdateNotFound(userDto.Id.ToString()));

            _mapper.Map(userDto, existingUser);

            var result = await _userManager.UpdateAsync(existingUser);
            if (!result.Succeeded)
                throw new ValidationException(UserErrorMessages.FailedToUpdateUser(
                    string.Join("; ", result.Errors.Select(e => e.Description))));

            return _mapper.Map<RequestUserDto>(existingUser);
        }

        public async Task<string> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id)
                 ?? throw new NotFoundException(UserErrorMessages.UserNotFound(id));

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new ValidationException(UserErrorMessages.FailedToDeleteUser(
                    string.Join("; ", result.Errors.Select(e => e.Description))));

            return $"User with id '{id}' has been successfully deleted.";
        }
    }
}
