using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.Services.Interfaces
{
    public interface IAuthenticationService
    {
        public  Task<UserDTO?> RegisterAsync(RegisterDTO registerData);
        public Task<LoginResponeDto?> LoginAsync(LoginDTO loginData);

    }
}
