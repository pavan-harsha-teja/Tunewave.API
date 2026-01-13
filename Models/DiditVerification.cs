namespace Tunewave.API.Models
{
    public class DiditVerification
    {
        public long Id { get; set; }

        public string? ReferenceId { get; set; }
        public string? DiditVerificationId { get; set; }

        public string? Status { get; set; }
        public string? EventType { get; set; }

        public string? VerificationUrl { get; set; }
        public int AttemptCount { get; set; } = 0;
        public bool IsBlocked { get; set; } = false;
        public int RegistrationId { get; set; }

        // OPTIONAL NAVIGATION PROPERTY
        public Registration Registration { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
