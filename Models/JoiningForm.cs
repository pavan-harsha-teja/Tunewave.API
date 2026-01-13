using Tunewave.API.Models;

public class JoiningForm
{
    public int Id { get; set; }
    public int InviteRequestId { get; set; }

    public string FullName { get; set; }
    public string Qualification { get; set; }
    public string Education { get; set; }          
    public string Gender { get; set; }
    public string Address { get; set; }
    public string City { get; set; }               
    public string Experience { get; set; }        
    public string BankAccountNo { get; set; }      
    public string IFSC { get; set; }               
    public bool IsCompleted { get; set; }          

    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
    public DateTime? UpdatedOn { get; set; }                

    public InviteRequest InviteRequest { get; set; }
}
