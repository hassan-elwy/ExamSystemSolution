using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.IdentityDtos.UserDtos
{
    public class AuthenticatedUserDTO
    {
        public int userId { get; set; }
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
