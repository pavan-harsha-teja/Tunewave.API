using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Tunewave.API.Data;
using Tunewave.API.DTOs;

namespace Tunewave.API.Controllers.AdminAuth
{
    [ApiController]
    [Route("api/admin/auth")]
    public class AdminAuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AdminAuthController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromForm] AdminLoginDto dto)
        {
            // 1️⃣ Validate admin
            var admin = _context.Users
                .FirstOrDefault(x =>
                    x.Email == dto.Email &&
                    x.IsActive);

            if (admin == null)
                return Unauthorized("Invalid email or password");

            // 2️⃣ Verify password (BCrypt)
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                admin.PasswordHash
            );

            if (!isPasswordValid)
                return Unauthorized("Invalid email or password");

            // 3️⃣ Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };

            // ✅ FIX: create key + creds before using them
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"])
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _configuration.GetValue<int>("JwtSettings:ExpiresInMinutes")
                ),
                signingCredentials: creds
            );

            // 5️⃣ Return token
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiresIn = _configuration.GetValue<int>("JwtSettings:ExpiresInMinutes") * 60
            });
        }
    }
}
