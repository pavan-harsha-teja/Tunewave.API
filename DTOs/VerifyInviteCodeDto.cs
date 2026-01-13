namespace Tunewave.API.DTOs
{
    public class VerifyInviteCodeDto
    {
        public int InviteRequestId { get; set; }
        public string ValidationCode { get; set; }
    }
}
