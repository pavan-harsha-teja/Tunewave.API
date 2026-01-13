using System.ComponentModel.DataAnnotations;

namespace Tunewave.API.DTOs
{
    public class InviteCodeActionDto
    {
        [Required]
        public int InviteRequestId { get; set; }

       
       public string Action { get; set; } = string.Empty;

        public string ValidationCode { get; set; }
    }
}
