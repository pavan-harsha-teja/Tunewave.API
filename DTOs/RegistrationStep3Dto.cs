using System;

namespace Tunewave.API.DTOs
{
    public class RegistrationStep3Dto
    {
        //public int RegistrationId { get; set; }
        public int InviteRequestId { get; set; }
        //public int RegistrationId { get; set; }

        // Checkbox: I have a separate office address
        public bool? HasSeparateOfficeAddress { get; set; }  // nullable

        public bool? IsGstRegistered { get; set; }

        // Dropdown: Address Proof (Aadhaar, Voter ID, Passport, etc.)
        public string? AddressProofType { get; set; }

        // Textbox: Address Proof Number
        public string? AddressProofNumber { get; set; }

        // File upload: Address proof document
        public IFormFile? AddressProofDocument { get; set; }

        // Date picker: Date of Birth
        public DateTime? DateOfBirth { get; set; }

        
    }
}
