namespace Tunewave.API.DTOs.Integrations
{
    public class DiditSessionRequest
    {
        public ContactDetails contact_details { get; set; }
        public ExpectedDetails expected_details { get; set; }
        public string workflow_id { get; set; }
        public string vendor_data { get; set; }
    }

    public class ContactDetails
    {
        public string email { get; set; }
        public string phone { get; set; }
    }

    public class ExpectedDetails
    {
        public string first_name { get; set; }
        public string last_name { get; set; }
    }

}
