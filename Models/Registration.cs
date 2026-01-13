using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tunewave.API.Models
{
    public class Registration
    {
        public int Id { get; set; }

        // Foreign Key
        public int InviteRequestId { get; set; }
        public InviteRequest InviteRequest { get; set; } = null!;

        // Status & EKYC
        public string? Status { get; set; } = "Pending";
        public string? EkycStatus { get; set; }
        public string? EkycRemarks { get; set; }
        public DateTime? EkycCompletedAt { get; set; }

        // Validation
        public string? ValidationCode { get; set; }

        // Personal Info
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string Email { get; set; } = null!;
        public string? GuardianName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // Address
        public string? StreetAddress { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? Country { get; set; }
        public bool? HasSeparateOfficeAddress { get; set; }
        public bool? IsGstRegistered { get; set; }

        // Application & Artist Info
       /* public string? ApplyingFor { get; set; }
        public string? ArtistBandPublicName { get; set; }
        public string? ArtistType { get; set; }*/
        // ================= STEP 2 =================
        public string? ApplyingFor { get; set; } = null!;

        // Artist
        public string? ArtistType { get; set; }
        public string? ArtistBandPublicName { get; set; }

        // Label
        public string? LabelName { get; set; }
        public string? LabelRepresentativeName { get; set; }

        // YouTube
        public string? ChannelName { get; set; }
        public string? ChannelURL { get; set; }
        public string? EmailIDLinkedwithchannel { get; set; }

        // Documents
        public string? AddressProofType { get; set; }
        public string? AddressProofNumber { get; set; }
        public string? AddressProofFilePath { get; set; }
        public string? PanNumber { get; set; }
        public string? PanCardFilePath { get; set; }

        // Agreement
        public bool? AgreeToTerms { get; set; }
        public string? AgreementPath { get; set; }

        // System fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? ZohoCustomerId { get; set; }
        public string? ZohoSyncStatus { get; set; }

        public string? ZohoSyncError { get; set; }
        public string? ZohoInvoiceId { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public string? InvoiceStatus { get; set; }
        // Add these inside your Registration class
        public string? DiditSyncError { get; set; }
        public string? NotificationError { get; set; }
        public string? GeneralError { get; set; }


        // Channel linked email
        [Column("ChannelLinkedEmail")]
        public string? ChannelLinkedEmail { get; set; }
        public string? DiditSessionId { get; set; }
        public string? DiditVerificationUrl { get; set; }
        public int DiditAttemptCount { get; set; } = 0;

    }
}
