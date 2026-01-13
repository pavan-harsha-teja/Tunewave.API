namespace Tunewave.API.DTOs.Integrations;

public class DiditWebhookDto
{
    public string ReferenceId { get; set; }
    public string Status { get; set; }
    public string Event { get; set; } = string.Empty;
    //public string Payload { get; set; } = string.Empty;
}
