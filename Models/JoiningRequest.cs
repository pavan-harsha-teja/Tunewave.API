namespace Tunewave.API.Models
{
    public class JoiningRequest
    {
        public int Id { get; set; }

        public int InviteRequestId { get; set; }
        public InviteRequest InviteRequest { get; set; }

        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }

        public string Address { get; set; }
        public string Qualification { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Registration Registration { get; set; }
    }
}
