namespace Tunewave.API.DTOs
{
    public class InviteResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? ArtistType { get; set; }
        public string? PublicName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? AdminWhatsappStatus { get; set; }

    }
}
