namespace Tunewave.API.DTOs
{
    public class RegistrationStep1Dto
    {
        public int InviteRequestId { get; set; }

        public string ValidationCode { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string GuardianName { get; set; } = null!;

        // Address
        public string StreetAddress { get; set; } = null!;
        public string AddressLine2 { get; set; } = null!;
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string Pincode { get; set; } = null!;
        public string Country { get; set; } = null!;
    }
}
