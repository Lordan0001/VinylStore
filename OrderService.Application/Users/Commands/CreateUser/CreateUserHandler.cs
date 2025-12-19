using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.User;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Models;

namespace OrderService.Application.Users.Commands.CreateUser
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        public CreateUserHandler(IMapper mapper, IUserRepository repository)
        {
            _mapper = mapper;
            _userRepository = repository;
        }
        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = _mapper.Map<User>(request.User);
            var created = await _userRepository.CreateUserAsync(user);

            return _mapper.Map<UserDto>(created);
        }
    }
}
