using IdentityService.BusinessLogic.Dto;
using IdentityService.DataAccess.Models;
using Mapster;

namespace IdentityService.BusinessLogic.Mapping
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ApplicationUser, UserDto>().TwoWays();

            //config.NewConfig<ApplicationUser, UserDto>();
            //config.NewConfig<UserDto, ApplicationUser>();

        }
    }
}
