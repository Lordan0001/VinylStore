using AutoMapper;
using IdentityService.BusinessLogic.Dto;
using IdentityService.DataAccess.Models;

namespace IdentityService.BusinessLogic
{
    public class MapProfiles : Profile
    {
        public MapProfiles()
        {
            CreateMap<ApplicationUser, UserDto>();
            CreateMap<UserDto, ApplicationUser>();


        }
    }
}
