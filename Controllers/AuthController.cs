using EcommerceAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DBHelper _db;
        private readonly IConfiguration _config;

        public AuthController(DBHelper db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }
       
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(Model.User user)
        {
            string role = _db.ValidateUser(user.Username, user.Password);

            if (string.IsNullOrEmpty(role))   // ✅ CORRECT CHECK
                return Unauthorized("Invalid username or password");

            var token = GenerateToken(user.Username, role);

            return Ok(new { token, role });   // 🔥 return role also
        }
        private string GenerateToken(string username, string role)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim("username", username),
        new Claim(ClaimTypes.Role, role)   // 🔥 IMPORTANT
    };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}