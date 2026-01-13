using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Tunewave.API.Models;

public class InviteRequest
{
    public int Id { get; set; }

    // ================= PERSONAL =================
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    // ================= ADDRESS =================
    public string? StreetAddress { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? Country { get; set; }

    // ================= PAN & DOB =================
    public string? PANNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }

    // ================= GUARDIAN =================
    public string? GuardianName { get; set; }

    // ================= APPLYING =================
    public string? ApplyingFor { get; set; }
    public string? ArtistType { get; set; }
    public string? PublicName { get; set; }

    // ================= FILE =================
    public string? PanCardFilePath { get; set; }

    // ================= OTP =================
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiresAt { get; set; }
    public bool? IsOtpVerified { get; set; }          // ✅ bit → bool

    // ================= INVITE =================
    public string? InviteCode { get; set; }
    public string? InviteSentStatus { get; set; }    // ✅ nvarchar → string
    public bool? IsUsed { get; set; }                  // ✅ bit → bool

    // ================= AGREEMENT =================
    public bool? AgreeToTerms { get; set; }            // ✅ bit → bool (NOT nullable)

    // ================= SYSTEM =================
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? Step2CompletedAt { get; set; }

    // ================= ADMIN =================
    public string? AdminWhatsappStatus { get; set; }

    // ================= NAVIGATION =================
    public Registration? Registration { get; set; }
    public ICollection<JoiningForm>? JoiningForms { get; set; }
}
