using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.IdentityDtos.UserDtos
{
    public class LoginResponeDto
    {
        public string firstName { get; set; }
        public string lastName { get; set; }

        public string role { get; set; } 
        public string email { get; set; }
        public string token { get; set; }
    }
}
