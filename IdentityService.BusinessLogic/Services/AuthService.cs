using IdentityService.BusinessLogic.Dto;
using IdentityService.BusinessLogic.Exceptions;
using IdentityService.BusinessLogic.Interfaces;
using IdentityService.DataAccess.Context;
using IdentityService.DataAccess.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.BusinessLogic.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenService _jwt;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        private readonly IRabbitMqPublisher _rabbitMqPublisher;

        public AuthService(UserManager<ApplicationUser> userManager, JwtTokenService jwt,
            IMapper mapper, ApplicationDbContext context, IRabbitMqPublisher rabbitMqPublisher)
        {
            _userManager = userManager;
            _jwt = jwt;
            _mapper = mapper;
            _context = context;
            _rabbitMqPublisher = rabbitMqPublisher;
        }

        public async Task<AuthTokensDto> RegisterAsync(UserDto userDto)
        {
            var user = _mapper.Map<ApplicationUser>(userDto);

            var result = await _userManager.CreateAsync(user, userDto.Password);
            if (!result.Succeeded)
                throw new NotFoundException(UserErrorMessages.FailedToRegister());

            await _userManager.AddToRoleAsync(user, "User");

            var requestUserDto = _mapper.Map<RequestUserDto>(user);
            await _rabbitMqPublisher.PublishAsync(requestUserDto);//push to rabbit

            var refresh = _jwt.GenerateRefreshToken();
            refresh.UserId = user.Id;

            _context.Add(refresh);
            await _context.SaveChangesAsync();

            return new AuthTokensDto
            {
                AccessToken = await _jwt.GenerateAccessToken(user),
                RefreshToken = refresh.Token
            };
        }

        public async Task<AuthTokensDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.Users
                .Include(x => x.RefreshToken)
                .FirstOrDefaultAsync(x => x.Email == dto.Email) ?? throw new NotFoundException(UserErrorMessages.FailedToLogin());

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new NotFoundException(UserErrorMessages.FailedToLogin());

            if (user.RefreshToken == null) //avoid admin seeding problem
            {
                user.RefreshToken = new RefreshToken
                {
                    Token = Guid.NewGuid().ToString("N"),
                    Created = DateTime.UtcNow,
                    Expires = DateTime.UtcNow.AddDays(7),
                    UserId = user.Id
                };
            }
            else
            {
                user.RefreshToken.Token = Guid.NewGuid().ToString("N");
                user.RefreshToken.Created = DateTime.UtcNow;
                user.RefreshToken.Expires = DateTime.UtcNow.AddDays(7);
            }
            await _context.SaveChangesAsync();

            return new AuthTokensDto
            {
                AccessToken = await _jwt.GenerateAccessToken(user),
                RefreshToken = user.RefreshToken.Token
            };
        }

        public async Task<AuthTokensDto> RefreshAccessTokenAsync(RefreshRequestDto refreshTokendto)
        {
            var refresh = await _context.Set<RefreshToken>()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshTokendto.Token);

            if (refresh == null || refresh.Expires < DateTime.UtcNow)
                throw new NotFoundException(UserErrorMessages.ExpiredRefreshToken());

            refresh.Token = Guid.NewGuid().ToString("N");
            refresh.Created = DateTime.UtcNow;
            refresh.Expires = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return new AuthTokensDto
            {
                AccessToken = await _jwt.GenerateAccessToken(refresh.User),
                RefreshToken = refresh.Token
            };
        }
    }
}
