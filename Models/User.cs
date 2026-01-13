/*namespace Tunewave.API.Models;

public class User : BaseEntity
{
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public string PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; }


}
*/
namespace Tunewave.API.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public int RoleId { get; set; }          // Foreign key to Roles
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // OTP fields
        public string? PasswordResetOtp { get; set; }
        public DateTime? OtpExpiryTime { get; set; }
        public bool IsOtpUsed { get; set; } = false;

        // Navigation property
        public Role Role { get; set; } = null!;
    }
}
