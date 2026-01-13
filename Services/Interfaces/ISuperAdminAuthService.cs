using Tunewave.API.DTOs;

namespace Tunewave.API.Services.Interfaces
{
    public interface ISuperAdminAuthService
    {
        Task<(bool Success, string Message, string? Token)> LoginAsync(AdminLoginDto dto);
        Task<(bool Success, string Message)> SendForgotPasswordOtpAsync(string email);
        Task<(bool Success, string Message)> ResetPasswordAsync(string email, string otp, string newPassword);
    }
}
