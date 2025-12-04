using IdentityService.BusinessLogic.Dto;

namespace IdentityService.BusinessLogic.Interfaces
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync(RequestUserDto message);
    }
}
