using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.DTOs.Admin;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Models;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IEmailService _emailService;
    private readonly ZohoCrmService _zohoCrmService;



    public AdminService(AppDbContext context, IWebHostEnvironment env, IEmailService emailService, ZohoCrmService zohoCrmService)
    {
        _context = context;
        _env = env;
        _emailService = emailService;
        _zohoCrmService = zohoCrmService;
    }

    // ===============================
    // INVITES
    // ===============================

    public async Task<List<InviteRequest>> GetInvites()
    {
        return await _context.InviteRequests
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<InviteRequest> GetInviteById(int inviteId)
    {
        var invite = await _context.InviteRequests
            .FirstOrDefaultAsync(x => x.Id == inviteId);

        if (invite == null)
            throw new Exception("Invite not found");

        return invite;
    }

    public async Task UpdateInviteStatus(int inviteId, string status)
    {
        var invite = await _context.InviteRequests
            .FirstOrDefaultAsync(x => x.Id == inviteId);

        if (invite == null)
            throw new Exception("Invite request not found");

        invite.Status = status;
        invite.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(status) &&
    status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
        {
            // 🔥 Generate validation code if not exists
            if (string.IsNullOrEmpty(invite.InviteCode))
            {
                invite.InviteCode = Guid.NewGuid()
                    .ToString("N")[..6]
                    .ToUpper(); // e.g. A9F3QX
            }

            invite.InviteSentStatus = "Sent";
            invite.IsUsed = false; // 🔒 important


            await _context.SaveChangesAsync(); // ✅ save BEFORE mail

            await _emailService.SendAsync(
                invite.Email!,
                "Your Invite Has Been Approved 🎉",
    $@"Hello {invite.FirstName},

Your invite request has been approved.

Validation Code: {invite.InviteCode}

Next Steps:
• Complete registration
• Upload agreement
• Finish eKYC

Thank you,
TuneWave Team"
            );

            return;
        }

        await _context.SaveChangesAsync();
    }



    public async Task ResendValidationCode(string email)
    {
        var invite = await _context.InviteRequests
            .FirstOrDefaultAsync(x => x.Email == email);

        if (invite == null)
            throw new Exception("Invite request not found");

        if (invite.Status != "Accepted")
            throw new Exception("Admin has not approved the invite yet");

        // Now safe to send the code
        await _emailService.SendAsync(
            invite.Email!,
            "Your Validation Code 🎉",
            $@"Hello {invite.FirstName},

Your validation code: {invite.InviteCode}

Next Steps:
• Complete registration
• Upload agreement
• Finish eKYC

Thank you,
TuneWave Team"
        );
    }


    // ===============================
    // REGISTRATIONS
    // ===============================
    public async Task<List<Registration>> GetRegistrations()
    {
        return await _context.Registrations
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Registration> GetRegistrationById(int registrationId)
    {
        var registration = await _context.Registrations
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
            throw new Exception("Registration not found");

        return registration;
    }



    /*public async Task<List<RegistrationDto>> GetRegistrations()
    {
        return await _context.Registrations
            .Include(r => r.InviteRequest)
            .Select(r => new RegistrationDto
            {
                Id = r.Id,
                InviteRequestId = r.InviteRequestId,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<RegistrationDto> GetRegistrationById(int registrationId)
    {
        var registration = await _context.Registrations
            .Include(r => r.InviteRequest)
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
            throw new Exception("Registration not found");

        return new RegistrationDto
        {
            Id = registration.Id,
            InviteRequestId = registration.InviteRequestId,
            Status = registration.Status,
            CreatedAt = registration.CreatedAt
        };
    }
    */
    public async Task UpdateEkycStatus(int registrationId, bool isVerified)
    {
        var registration = await _context.Registrations
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
            throw new Exception("Registration not found");

        registration.EkycStatus = isVerified ? "Verified" : "Rejected";
        registration.Status = isVerified ? "EkycCompleted" : "EkycRejected";
        registration.EkycCompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task UploadAgreement(int registrationId, IFormFile file)
    {
        var registration = await _context.Registrations
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
            throw new Exception("Registration not found");

        var folder = Path.Combine(_env.WebRootPath, "agreements");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var fileName = $"{registrationId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(folder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        registration.AgreementPath = fileName;
        registration.Status = "AgreementUploaded";

        await _context.SaveChangesAsync();
    }
    // ===============================
    // ZOHO AUTO-INVOICE (YOUTUBE)
    // ===============================
    /*
    private async Task AutoCreateZohoInvoiceIfYouTubeAsync(Registration registration)
    {
        // Safety check
        if (!string.IsNullOrEmpty(registration.ZohoInvoiceId))
            return;

        var invite = await _context.InviteRequests
            .FirstOrDefaultAsync(x => x.Id == registration.InviteRequestId);

        if (invite == null)
            throw new Exception("InviteRequest not found");

        // 1️⃣ Zoho Customer
        var customerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
        registration.ZohoCustomerId = customerId;

        // 2️⃣ Zoho Invoice
        var invoiceDto = new ZohoInvoiceDto
        {
            CustomerId = customerId,
            Notes = "Tunewave YouTube Registration Fee",
            Items = new()
        {
            new ZohoInvoiceItemDto
            {
                description = "Tunewave Registration Fee",
                Quantity = 1,
                Rate = 899
            }
        }
        };

        var invoiceId =
            await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);

        // 3️⃣ Auto-send invoice email
        await _zohoCrmService.SendInvoiceAsync(invoiceId);

        // 4️⃣ Persist
        registration.ZohoInvoiceId = invoiceId;
        registration.InvoiceAmount = 899;
        registration.InvoiceStatus = "SENT";
        registration.ZohoSyncStatus = "INVOICE_SENT";
    }*/

}
