using Microsoft.AspNetCore.Identity;


namespace IdentityService.DataAccess.Models
{
    public class ApplicationUser : IdentityUser
    {
        public RefreshToken? RefreshToken { get; set; }
    }
}
