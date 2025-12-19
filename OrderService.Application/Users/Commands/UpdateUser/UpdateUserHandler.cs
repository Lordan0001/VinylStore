using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.User;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Models;

namespace OrderService.Application.Users.Commands.UpdateUser
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public UpdateUserHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }
        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var updatedUser = await _userRepository.GetUserByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"User with id: {request.Id} not found");

            updatedUser.UserName = request.User.UserName;
            updatedUser.Email = request.User.Email;
            await _userRepository.UpdateUserAsync(updatedUser);

            return _mapper.Map<UserDto>(updatedUser);
        }
    }
}
