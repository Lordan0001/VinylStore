using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityService.BusinessLogic.Dto
{
    public class RefreshRequestDto
    {
        public string Token { get; set; } = string.Empty;
    }
}