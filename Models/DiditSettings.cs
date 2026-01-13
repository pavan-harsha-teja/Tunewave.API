namespace Tunewave.API.Models
{
    public class DiditSettings
    {
        public string ApiKey { get; set; }
        public string AppId { get; set; }
        public string BaseUrl { get; set; }
        public bool UseMock { get; set; } = false;
        public string WorkflowId { get; set; }


    }
}
