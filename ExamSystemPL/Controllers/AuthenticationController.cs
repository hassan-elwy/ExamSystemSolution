using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Models.IdentityModule;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Identity.Client;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using IAuthenticationService = ExamSystemBLL.Services.Interfaces.IAuthenticationService;

namespace ExamSystemPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        { 
            _authenticationService=authenticationService;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO LoginDto)
        {
            var result =await _authenticationService.LoginAsync(LoginDto);   

            if(result !=null)
            { return Ok(result); }
            else { return NotFound(); }

        }

        [HttpPost("Register")]

        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            var result = await _authenticationService.RegisterAsync(registerDTO);

            if (result != null)
            { return Ok(result); }
            else { return NotFound(); }

        }

        [Authorize]
        [HttpGet("GetAuthenticatedUser")]
        public async Task<ActionResult<AuthenticatedUserDTO>> GetCurrentSession()
        {
            try
            {
                var UserDto = await GetAuthenticatedUserAsync();
                return Ok(UserDto);
            }
            catch (Exception ex)
            { return BadRequest(ex); }
        }

    }
}
