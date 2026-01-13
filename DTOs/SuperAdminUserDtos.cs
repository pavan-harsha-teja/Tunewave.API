namespace Tunewave.API.DTOs
{
    public class AddAdminUserDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class ResetPasswordOtpDto
    {
        public string Email { get; set; } = null!;
    }

    public class ChangePasswordWithOtpDto
    {
        public string Email { get; set; } = null!;
        public string Otp { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
