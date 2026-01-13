namespace Tunewave.API.DTOs.Admin;

public class RegistrationDto
{
    public int Id { get; set; }
    public int InviteRequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
