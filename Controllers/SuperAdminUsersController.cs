using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Tunewave.API.Data;
using Tunewave.API.DTOs;
using Tunewave.API.Models;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/superadmin/users")]
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminAdminUsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private const string SUPERADMIN_EMAIL = "admin@forms.tunewavein";

        public SuperAdminAdminUsersController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // =================== ADD USER ===================
        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromForm] AddAdminUserDto dto)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                return BadRequest("User already exists");

            // ✅ Fetch the Admin role from Roles table
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (role == null)
                return BadRequest("Role 'Admin' does not exist in Roles table");

            // ✅ Create new user with RoleId
            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = role.Id,  // must set RoleId
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User added successfully");
        }
        /*
        [HttpPost("add")]
        public async Task<IActionResult> AddUser(AddAdminUserDto dto)
        {
            if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                return BadRequest("User already exists");

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = role.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User added successfully");
        }*/

        // =================== SUSPEND USER ===================
        [HttpPut("suspend/{userId}")]
        public async Task<IActionResult> SuspendUser([FromForm] Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound("User not found");

            user.IsActive = false;
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("User suspended");
        }

        // =================== SEND RESET PASSWORD OTP ===================
        [HttpPost("reset-password/send-otp")]
        public async Task<IActionResult> SendResetOtp([FromForm] ForgotPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email && x.IsActive);
            if (user == null)
                return NotFound("Email not found");

            // Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();
            user.PasswordResetOtp = BCrypt.Net.BCrypt.HashPassword(otp);
            user.OtpExpiryTime = DateTime.UtcNow.AddMinutes(10);
            user.IsOtpUsed = false;

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _emailService.SendAsync(
                user.Email,
                "Password Reset OTP",
                $"Your OTP is {otp}. It expires in 10 minutes."
            );

            return Ok("OTP sent to email");
        }

        // =================== CHANGE PASSWORD USING OTP ===================
        [HttpPost("reset-password/change")]
        public async Task<IActionResult> ChangePassword([FromForm] ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email && x.IsActive);
            if (user == null)
                return NotFound("User not found");

            if (user.OtpExpiryTime == null || user.OtpExpiryTime < DateTime.UtcNow)
                return BadRequest("OTP expired");

            if (string.IsNullOrEmpty(user.PasswordResetOtp) ||
                !BCrypt.Net.BCrypt.Verify(dto.Otp, user.PasswordResetOtp))
                return BadRequest("Invalid OTP");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.PasswordResetOtp = null;
            user.OtpExpiryTime = null;
            user.IsOtpUsed = true;

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Password changed successfully");
        }

        // =================== GET ALL USERS ===================
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(x => new
                {
                    x.Id,
                    x.Email,
                    x.IsActive,
                    x.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
