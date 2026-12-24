using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Models.IdentityModule;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ExamSystemBLL.Services.Classes
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<Appuser> _userManager;
        private readonly IConfiguration _config;
        private readonly IUnitOfWork _uof;
        public AuthenticationService(UserManager<Appuser> userManager, IConfiguration configuration, IUnitOfWork uof)
        {
            this._userManager = userManager;
            this._config = configuration;
            _uof = uof;

        }

        //role determined there
        public async Task<LoginResponeDto?> LoginAsync(LoginDTO loginData)
        {
            try
            {

                loginData.Email = loginData.Email.Trim().ToLower();
                var user = await _userManager.FindByEmailAsync(loginData.Email);
                var DomainUser = await _uof.GetReposatory<User>().GetById(user.AppId);
                if (user is null)
                { return null; }


                var IsPasswordValid = await _userManager.CheckPasswordAsync(user, loginData.Password);

                if (!IsPasswordValid)
                { return null; }


                if(CheckAdmin(loginData))
                    return new LoginResponeDto() { email = loginData.Email, token = CreateToken(user), firstName = DomainUser.FirstName, lastName = DomainUser.LastName, role = "Admin" };                
                else
                    return new LoginResponeDto() { email = loginData.Email, token = CreateToken(user), firstName = DomainUser.FirstName, lastName = DomainUser.LastName, role = "Student" };

            }
            catch (Exception ex) { Console.WriteLine(ex); return null; }

        }
        public async Task<UserDTO?> RegisterAsync(RegisterDTO registerData)
        {
            User? domainUser = null;
            try
            {
                var email = registerData.Email.Trim().ToLowerInvariant();
                registerData.Email = email;

                if (await _userManager.FindByEmailAsync(email) is not null)
                    return null;

                domainUser = await CreateDomainUser(registerData);

                if (domainUser is null) return null;

                var identityUser = new Appuser { UserName = email, Email = email, AppId = domainUser.Id };
                var result = await _userManager.CreateAsync(identityUser, registerData.Password);

                if (!result.Succeeded)
                {
                    _uof.GetReposatory<User>().Delete(domainUser);
                    _uof.SaveChanges();
                    return null;
                }
                return new UserDTO { Email = email, Token = CreateToken(identityUser) };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                if (domainUser is not null)
                {

                    _uof.GetReposatory<User>().Delete(domainUser);
                    _uof.SaveChanges();
                }
                return null;
            }
        }

        private async Task<User?> CreateDomainUser(RegisterDTO registerData)
        {
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(registerData.Password));

            string hashPassword = Convert.ToHexString(hashBytes);

            var user = new User() { FirstName = registerData.FirstName, LastName = registerData.LastName, Email = registerData.Email, PasswordHash = hashPassword };
            _uof.GetReposatory<User>().Add(user);
            bool IsCreated = await _uof.SaveChanges();
            if (IsCreated)
            { return user; }
            else
            { return null; }
        }
        private string CreateToken(Appuser user)
        {

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email,user.Email!),
                new Claim(JwtRegisteredClaimNames.Name,user.Email!),
                new Claim(JwtRegisteredClaimNames.NameId,user.AppId.ToString()),
                new Claim(ClaimTypes.Role, user.AppRole.ToString())
            };


            var secretKey = _config["JWTOptions:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));

            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var Token = new JwtSecurityToken
            (
                issuer: _config["JWTOptions:Issuer"],
                audience: _config["JWTOptions:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: claims,
                signingCredentials: cred
            );

            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
  
        private bool CheckAdmin(LoginDTO loginData)
        {
            if (loginData.Email == _config.GetSection("AdminCredientials")["Email"]
                &&loginData.Password== _config.GetSection("AdminCredientials")["Password"])
            { return true; }
            else
            { return false; }


        }
    }
}
