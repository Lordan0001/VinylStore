using MapsterMapper;
using MediatR;
using OrderService.Application.Dto.User;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Models;

namespace OrderService.Application.Users.Commands.SyncUser
{
    public class SyncUserHandler : IRequestHandler<SyncUserCommand, UserDto>
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public SyncUserHandler(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<UserDto> Handle(SyncUserCommand request, CancellationToken ct)
        {
            var entity = _mapper.Map<User>(request.User);
            var created = await _repo.CreateUserAsync(entity);

            return _mapper.Map<UserDto>(created);
        }
    }
}
