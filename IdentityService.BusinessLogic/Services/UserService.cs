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
        public UserService(UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<List<UserDto>> GetUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto> GetUserById(string id)
        {
            var user = _userManager.FindByIdAsync(id);

            if (user == null)
                throw new NotFoundException($"User with id '{id}' was not found.");

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateUser(UserDto userDto)
        {
            var user = _mapper.Map<ApplicationUser>(userDto);
            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
            {
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> UpdateUser(UserDto userDto)
        {
            var user = _mapper.Map<ApplicationUser>(userDto);
            //var exixstingUser = await _userManager.FindByIdAsync(user.Id);
            await _userManager.UpdateAsync(user); // see if works
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                throw new NotFoundException($"User with id '{id}' was not found.");

            var deletedUser = await _userManager.DeleteAsync(user);
            return _mapper.Map<UserDto>(deletedUser);

        }
    }
}
