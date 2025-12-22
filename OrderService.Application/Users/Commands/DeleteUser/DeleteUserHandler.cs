using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.User;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Users.Commands.DeleteUser
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, UserDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        public DeleteUserHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }
        public async Task<UserDto> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var deletedUser = await _userRepository.DeleteUserAsync(request.Id)
                ?? throw new NotFoundException("User", request.Id);

            return _mapper.Map<UserDto>(deletedUser);
        }
    }
}
