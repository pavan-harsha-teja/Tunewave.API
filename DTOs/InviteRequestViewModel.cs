using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace Tunewave.API.DTOs
{
    public class InviteRequestViewModel
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        public string? StreetAddress { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? Country { get; set; }

        public string? PANNumber { get; set; }
        public string? GuardianName { get; set; }
        public string? ApplyingFor { get; set; }
        public IFormFile? PanCardFile { get; set; }
        /*
                [Required]
                public string FirstName { get; set; }

                [Required]
                public string LastName { get; set; }

                [Required]
                public string PhoneNumber { get; set; }

                [Required, EmailAddress]
                public string Email { get; set; }

                [Required]
                public string AddressLine1 { get; set; }

                public string? AddressLine2 { get; set; }
                public string? City { get; set; }
                public string? State { get; set; }
                public string? PinCode { get; set; }
                public string? Country { get; set; }

                [Required]
                public string PANNumber { get; set; }

                [Required]
                public DateTime DateOfBirth { get; set; }

                public string? FatherMotherName { get; set; }

                [Required]
                public string ApplyingFor { get; set; }

                public IFormFile? PanCardFile { get; set; }*/
    }
}
