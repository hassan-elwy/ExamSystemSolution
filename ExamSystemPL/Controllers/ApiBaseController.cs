using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ExamSystemPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiBaseController : ControllerBase
    {
        [NonAction]
        public async Task<AuthenticatedUserDTO?> GetAuthenticatedUserAsync()
        {
            try
            {

                int AppId = int.Parse(
               User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(JwtRegisteredClaimNames.NameId)
               ?? throw new UnauthorizedAccessException()
               );

                string Email = User.FindFirstValue(ClaimTypes.Email)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Email)
                ?? throw new UnauthorizedAccessException();
                var token = await HttpContext.GetTokenAsync("access_token");

                var user = new AuthenticatedUserDTO() { Email = Email, userId = AppId, Token = token! };

                return user;

            }
            catch (Exception ex)
            { Console.WriteLine(ex.Message); return null; }

        }

    }
}
