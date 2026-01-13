using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.DTOs;
using Tunewave.API.Models;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations
{
    public class SuperAdminAuthService : ISuperAdminAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;

        public SuperAdminAuthService(AppDbContext context, IJwtService jwtService, IEmailService emailService)
        {
            _context = context;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        // =========================
        // LOGIN
        // =========================
        public async Task<(bool Success, string Message, string? Token)> LoginAsync(AdminLoginDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return (false, "Email and password are required", null);

            var superAdmin = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            // 🔹 CREATE SUPERADMIN IF NOT EXISTS (ONE-TIME)
            if (superAdmin == null)
            {
                superAdmin = new User
                {
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    RoleId = 1 // SuperAdmin RoleId, make sure Role exists in Roles table
                };

                _context.Users.Add(superAdmin);
                await _context.SaveChangesAsync();

                var token = _jwtService.GenerateSuperAdminToken(superAdmin);
                return (true, "SuperAdmin created and logged in", token);
            }

            if (!superAdmin.IsActive)
                return (false, "SuperAdmin is inactive", null);

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, superAdmin.PasswordHash))
                return (false, "Invalid password", null);

            var jwtToken = _jwtService.GenerateSuperAdminToken(superAdmin);
            return (true, "Login successful", jwtToken);
        }

        // =========================
        // FORGOT PASSWORD → SEND OTP
        // =========================
        public async Task<(bool Success, string Message)> SendForgotPasswordOtpAsync(string email)
        {
            var superAdmin = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email == email && x.IsActive);

            if (superAdmin == null)
                return (false, "Email not found");

            // Only allow OTP for SuperAdmin role
            if (superAdmin.Role.Name != "SuperAdmin")
                return (false, "Unauthorized email");

            var otp = new Random().Next(100000, 999999).ToString();

            superAdmin.PasswordResetOtp = otp; // can hash if needed
            superAdmin.OtpExpiryTime = DateTime.UtcNow.AddMinutes(10);
            superAdmin.IsOtpUsed = false;

            await _context.SaveChangesAsync();

            await _emailService.SendAsync(
                superAdmin.Email,
                "Password Reset OTP",
                $"Your OTP is {otp}. It expires in 10 minutes."
            );

            return (true, "OTP sent successfully");
        }

        // =========================
        // RESET PASSWORD USING OTP
        // =========================
        public async Task<(bool Success, string Message)> ResetPasswordAsync(string email, string otp, string newPassword)
        {
            var superAdmin = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email == email && x.IsActive);

            if (superAdmin == null)
                return (false, "Invalid email");

            // Only SuperAdmin
            if (superAdmin.Role.Name != "SuperAdmin")
                return (false, "Unauthorized");

            if (superAdmin.IsOtpUsed ||
                superAdmin.PasswordResetOtp != otp ||
                superAdmin.OtpExpiryTime == null ||
                superAdmin.OtpExpiryTime < DateTime.UtcNow)
            {
                return (false, "Invalid or expired OTP");
            }

            superAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            superAdmin.IsOtpUsed = true;
            superAdmin.PasswordResetOtp = null;
            superAdmin.OtpExpiryTime = null;

            await _context.SaveChangesAsync();

            return (true, "Password changed successfully");
        }
    }
}
