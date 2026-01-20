using Microsoft.CodeAnalysis.Differencing;
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.DTOs;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Helpers;
using Tunewave.API.Models;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations
{
    public class InviteFlowService : IInviteFlowService
    {
        private readonly AppDbContext _db;
        private readonly ZohoCrmService _zohoCrmService;
        private readonly IIntegrationService _integrationService;
        private readonly IEmailService _emailService;
        private readonly IWhatsAppService _whatsAppService;




        public InviteFlowService(
    AppDbContext db,
    ZohoCrmService zohoCrmService,
    IIntegrationService integrationService,
        IEmailService emailService,
            IWhatsAppService whatsAppService


)
        {
            _db = db;
            _zohoCrmService = zohoCrmService;
            _integrationService = integrationService;
            _emailService = emailService;
            _whatsAppService = whatsAppService;


        }
        /*
        public InviteFlowService(AppDbContext db)
        {
            _db = db;
            _zohoCrmService = zohoCrmService;

        }*/

        public async Task<int> SubmitInviteAsync(InviteRequestViewModel dto, string? panPath)
        {
            var invite = new InviteRequest
            {
                /*FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PANNumber = dto.PANNumber,
                PanCardFilePath = panPath,
                Status = "PendingAdminApproval",
                CreatedAt = DateTime.UtcNow*/
                 // Personal
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,

                // Address (MANDATORY IN DB)
                StreetAddress = dto.StreetAddress ?? "",
                AddressLine2 = dto.AddressLine2 ?? "",
                City = dto.City ?? "",
                State = dto.State ?? "",
                Pincode = dto.Pincode ?? "",
                Country = dto.Country ?? "",

                // PAN & Guardian
                PANNumber = dto.PANNumber,
                GuardianName = dto.GuardianName ?? "",

                // Applying
                ApplyingFor = dto.ApplyingFor ?? "",

                // File
                PanCardFilePath = panPath,

                // OTP / Invite
                IsOtpVerified = false,
                InviteSentStatus = "NotSent",
                IsUsed = false,

                // ✅ IMPORTANT
                AdminWhatsappStatus = "NOT_SENT",

                // System
                Status = "PendingAdminApproval",
                CreatedAt = DateTime.UtcNow
            };

            //_db.InviteRequests.Add(invite);
           // await _db.SaveChangesAsync();
            _db.InviteRequests.Add(invite);
            await _db.SaveChangesAsync();

            // ================= USER EMAIL =================
            var userSubject = "Application Received – Tunewave";
            var userBody = $@"
Dear {invite.FirstName},

Thank you for submitting your application.

We have successfully received your invite request. Our team will review it and update you regarding the next steps shortly.

Best regards,
Tunewave Team
";
            await _emailService.SendAsync(invite.Email, userSubject, userBody);

            // ================= USER WHATSAPP =================
            await _whatsAppService.SendUserOtpAsync(
               invite.PhoneNumber,
               $"Dear {invite.FirstName}, we have received your application. Our team will review it and update you on the next steps shortly. – Tunewave"
            );

            /*
            // ================= ADMIN WHATSAPP =================
            var adminMessage = $@"
📥 New Invite Request

👤 {invite.FirstName} {invite.LastName}
📧 {invite.Email}
📞 {invite.PhoneNumber}
🆔 Invite ID: {invite.Id}
🛑 Status: PendingAdminApproval
";
            await _whatsAppService.SendAdminNotificationAsync(adminMessage);

            invite.AdminWhatsappStatus = "SENT";*/
            await _db.SaveChangesAsync();

            return invite.Id;
        }
        

        public async Task<(bool, string)> AdminActionAsync(InviteCodeActionDto dto)
        {
            var invite = await _db.InviteRequests.FindAsync(dto.InviteRequestId);
            if (invite == null) return (false, "Invite not found");

            invite.Status = dto.Action;
            await _db.SaveChangesAsync();
            return (true, "Action completed");
        }
        /*
        public async Task<(bool Success, string Message)> VerifyInviteCodeAsync(
    VerifyInviteCodeDto dto)
        {
            var invite = await _db.InviteRequests
                .FirstOrDefaultAsync(x => x.Id == dto.InviteRequestId);

            if (invite == null)
                return (false, "Invite request not found");

            if (!string.Equals(invite.Status, "Accepted", StringComparison.OrdinalIgnoreCase))
                return (false, "Invite not accepted by admin");

            if (invite.IsUsed == true)
                return (false, "Validation code already used");

            if (!string.Equals(invite.InviteCode, dto.ValidationCode, StringComparison.OrdinalIgnoreCase))
                return (false, "Invalid validation code");

            // ✅ SUCCESS
            invite.Status = "Verified";
            //invite.IsUsed = true;
            invite.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return (true, "Validation code verified successfully");
        }*/  /*
        public async Task<(bool Success, string Message, int? InviteRequestId)> VerifyInviteCodeByCodeAsync(string validationCode)
        {
            var invite = await _db.InviteRequests
                .FirstOrDefaultAsync(x => x.InviteCode == validationCode);

            if (invite == null)
                return (false, "Invalid validation code", null);

            if (!string.Equals(invite.Status, "Accepted", StringComparison.OrdinalIgnoreCase))
                return (false, "Invite not accepted by admin", invite.Id);

            if (invite.IsUsed == true)
                return (false, "Validation code already used", invite.Id);

            // ✅ SUCCESS
            invite.Status = "Verified";
            //invite.IsUsed = true; // optional if you want to mark as used
            invite.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return (true, "Validation code verified successfully", invite.Id);
        }*/
        public async Task<(bool Success, string Message, int? InviteRequestId)>
VerifyInviteCodeByCodeAsync(string validationCode)
        {
            var invite = await _db.InviteRequests
                .FirstOrDefaultAsync(x => x.InviteCode == validationCode);

            if (invite == null)
                return (false, "Invalid validation code", null);

            if (!string.Equals(invite.Status, "Accepted", StringComparison.OrdinalIgnoreCase))
                return (false, "Invite not accepted by admin", invite.Id);

            if (invite.IsUsed == true)
                return (false, "Registration already completed", invite.Id);

            return (true, "Validation code verified successfully", invite.Id);
        }




        public async Task<(bool, string)> Step1Async(RegistrationStep1Dto dto)

        {
            /* var invite = await _db.InviteRequests
    .FirstOrDefaultAsync(x => x.Id == dto.InviteRequestId);

if (invite == null)
    return (false, "Invite request not found");

if (invite.Status != "Verified")
    return (false, "Please verify validation code before registration");
  */
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Basic validation
            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, "Email is required");
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                return (false, "First name and Last name are required");
            if (string.IsNullOrWhiteSpace(dto.ValidationCode))
                return (false, "Validation code is required");

            var reg = await GetOrCreateRegistration(dto.InviteRequestId);

            // Map all required fields
            reg.FirstName = dto.FirstName;
            reg.LastName = dto.LastName;
            reg.PhoneNumber = dto.PhoneNumber;
            reg.Email = dto.Email;
            reg.GuardianName = dto.GuardianName;
            reg.ValidationCode = dto.ValidationCode;

            // Address mapping
            reg.StreetAddress = dto.StreetAddress;
            reg.AddressLine2 = dto.AddressLine2;
            reg.City = dto.City;
            reg.State = dto.State;
            reg.Pincode = dto.Pincode;
            reg.Country = dto.Country;

            // System fields
            reg.Status = "Step1Completed"; // or whatever default you want
            reg.CreatedAt = DateTime.UtcNow;
            reg.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return (true, "Step 1 completed successfully");
        }

        /*public async Task<(bool, string)> Step2Async(RegistrationStep2Dto dto)
        {
            var reg = await GetOrCreateRegistration(dto.InviteRequestId);
            reg.ApplyingFor = dto.ApplyingFor;
            reg.ArtistType = dto.ArtistType;
            reg.ArtistBandPublicName = dto.ArtistBandPublicName;

            await _db.SaveChangesAsync();
            return (true, "Step 2 completed");
        }*/
        public async Task<(bool Success, string Message)> Step2Async(RegistrationStep2Dto dto)
        {
            var reg = await GetOrCreateRegistration(dto.InviteRequestId);

            // Validate based on ApplyingFor
            if (dto.ApplyingFor?.Equals("Artist", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (string.IsNullOrEmpty(dto.ArtistType) || string.IsNullOrEmpty(dto.ArtistBandPublicName))
                    throw new Exception("Artist details are required");
            }
            else if (dto.ApplyingFor?.Equals("Label", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (string.IsNullOrEmpty(dto.LabelName) || string.IsNullOrEmpty(dto.LabelRepresentativeName))
                    throw new Exception("Label details are required");
            }
            else if (dto.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (string.IsNullOrEmpty(dto.ChannelName) || string.IsNullOrEmpty(dto.ChannelURL) || string.IsNullOrEmpty(dto.EmailIDLinkedwithchannel))
                    throw new Exception("YouTube details are required");
            }
            else
            {
                throw new Exception("Invalid ApplyingFor value");
            }

            // ✅ Save values to DB
            reg.ApplyingFor = dto.ApplyingFor;
            reg.ArtistType = dto.ArtistType;
            reg.ArtistBandPublicName = dto.ArtistBandPublicName;
            reg.LabelName = dto.LabelName;
            reg.LabelRepresentativeName = dto.LabelRepresentativeName;
            reg.ChannelName = dto.ChannelName;
            reg.ChannelURL = dto.ChannelURL;
            reg.EmailIDLinkedwithchannel = dto.EmailIDLinkedwithchannel;

            reg.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return (true, "Step 2 completed successfully");
        }
        /*
        public async Task<(bool Success, string Message)> Step2Async(RegistrationStep2Dto dto)
        {
            if (dto.ApplyingFor == "Artist")
            {
                if (string.IsNullOrEmpty(dto.ArtistType) ||
                    string.IsNullOrEmpty(dto.ArtistBandPublicName))
                    throw new Exception("Artist details are required");
            }
            else if (dto.ApplyingFor == "Label")
            {
                if (string.IsNullOrEmpty(dto.LabelName) ||
                    string.IsNullOrEmpty(dto.LabelRepresentativeName))
                    throw new Exception("Label details are required");
            }
            else if (dto.ApplyingFor == "Youtube")
            {
                if (string.IsNullOrEmpty(dto.ChannelName) ||
                    string.IsNullOrEmpty(dto.ChannelURL) ||
                    string.IsNullOrEmpty(dto.EmailIDLinkedwithchannel))
                    throw new Exception("YouTube details are required");
            }
            else
            {
                throw new Exception("Invalid ApplyingFor value");
            }

            
            await _db.SaveChangesAsync();


            return (true, "Step 2 completed successfully");
        }
        */




        public async Task<(bool, string)> Step3Async(RegistrationStep3Dto dto)
        {
            var reg = await GetOrCreateRegistration(dto.InviteRequestId);

            reg.HasSeparateOfficeAddress = dto.HasSeparateOfficeAddress;
            reg.IsGstRegistered = dto.IsGstRegistered;

            reg.AddressProofType = dto.AddressProofType;
            reg.AddressProofNumber = dto.AddressProofNumber;

            reg.DateOfBirth = dto.DateOfBirth;

            if (dto.AddressProofDocument != null)
            {
                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "address-proof");

                reg.AddressProofFilePath =
                    await FileUploadHelper.UploadAsync(dto.AddressProofDocument, folderPath);
            }

            await _db.SaveChangesAsync();

            return (true, "Step 3 completed successfully");
        }

        #region Commented code

        /*
        public async Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId)>
    Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId, null);

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;

            try
            {
                var invite = await _db.InviteRequests
                    .FirstOrDefaultAsync(i => i.Id == registration.InviteRequestId);

                if (invite != null)
                {
                    zohoCustomerId =
                        await _zohoCrmService.GetZohoCustomerIdAsync(invite);

                    registration.ZohoCustomerId = zohoCustomerId;
                    registration.ZohoSyncStatus = "SUCCESS";
                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId
            );
        }
        */
        /*
        public async Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId, string? ZohoInvoiceId)>
Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId, null, null);

            // =========================
            // 1️⃣ Update final registration fields
            // =========================
            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;
            string? zohoInvoiceId = null;

            try
            {
                // =========================
                // 2️⃣ Create or get Zoho Customer
                // =========================
                var invite = await _db.InviteRequests
                    .FirstOrDefaultAsync(i => i.Id == registration.InviteRequestId);

                if (invite != null)
                {
                    zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);

                    registration.ZohoCustomerId = zohoCustomerId;
                    registration.ZohoSyncStatus = "SUCCESS";

                    // =========================
                    // 3️⃣ CREATE INVOICE (₹899) IF CUSTOMER CREATED
                    // =========================
                    var invoiceDto = new ZohoInvoiceDto
                    {
                        CustomerId = zohoCustomerId,
                        Notes = "Registration Fee",
                        Items = new List<ZohoInvoiceItemDto>
                {
                    new ZohoInvoiceItemDto
                    {
                        description = "Tunewave Registration Fee",
                        Quantity = 1,
                        Rate = 899
                    }
                }
                    };

                    zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);

                    registration.ZohoInvoiceId = zohoInvoiceId;
                    registration.InvoiceAmount = 899;
                    registration.InvoiceStatus = "CREATED";
                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            // =========================
            // 4️⃣ Save changes to DB
            // =========================
            await _db.SaveChangesAsync();

            // =========================
            // 5️⃣ Return all info
            // =========================
            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId
            );
        }*/ /*
        public async Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId, string? ZohoInvoiceId)>
Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId, null, null);

            // =========================
            // 1️⃣ Finalize Registration
            // =========================
            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;
            string? zohoInvoiceId = null;

            try
            {
                // =========================
                // 2️⃣ Get Invite
                // =========================
                var invite = await _db.InviteRequests
                    .FirstOrDefaultAsync(i => i.Id == registration.InviteRequestId);

                if (invite == null)
                    throw new Exception("Invite request not found");

                // =========================
                // 3️⃣ CREATE / GET ZOHO CUSTOMER (ALL USERS)
                // =========================
                zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);

                registration.ZohoCustomerId = zohoCustomerId;
                registration.ZohoSyncStatus = "SUCCESS";

                // =========================
                // 4️⃣ CREATE INVOICE ONLY FOR YOUTUBE
                // =========================
                if (!string.IsNullOrWhiteSpace(registration.ApplyingFor) &&
                    registration.ApplyingFor.Equals("YouTube", StringComparison.OrdinalIgnoreCase))
                {
                    var invoiceDto = new ZohoInvoiceDto
                    {
                        CustomerId = zohoCustomerId,
                        Notes = "Tunewave YouTube Registration Fee",
                        Items = new List<ZohoInvoiceItemDto>
                {
                    new ZohoInvoiceItemDto
                    {
                        description = "Tunewave YouTube Registration",
                        Quantity = 1,
                        Rate = 899
                    }
                }
                    };

                    zohoInvoiceId =
                        await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);

                    registration.ZohoInvoiceId = zohoInvoiceId;
                    registration.InvoiceAmount = 899;
                    registration.InvoiceStatus = "CREATED";
                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            // =========================
            // 5️⃣ Save to DB
            // =========================
            await _db.SaveChangesAsync();

            // =========================
            // 6️⃣ Return Response
            // =========================
            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId
            );
        }*/  /*
        public async Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId, string? ZohoInvoiceId, string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId, null, null, null, null,0);

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;
            string? zohoInvoiceId = null;
            string? diditSessionId = null;
            string? diditVerificationUrl = null;
            int diditAttemptCount = 0;


            try
            {
                var invite = registration.InviteRequest;
                if (invite != null)
                {
                    // 1️⃣ Create or get Zoho Customer
                    zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                    registration.ZohoCustomerId = zohoCustomerId;
                    registration.ZohoSyncStatus = "SUCCESS";

                    // 2️⃣ Create Invoice only for YouTube (case-insensitive)
                    if (!string.IsNullOrWhiteSpace(registration.ApplyingFor) &&
                        registration.ApplyingFor.Equals("YouTube", StringComparison.OrdinalIgnoreCase))
                    {
                        var invoiceDto = new ZohoInvoiceDto
                        {
                            CustomerId = zohoCustomerId,
                            Notes = "Registration Fee",
                            Items = new List<ZohoInvoiceItemDto>
                    {
                        new ZohoInvoiceItemDto
                        {
                            description = "Tunewave Registration Fee",
                            Quantity = 1,
                            Rate = 899
                        }
                    }
                        };

                        zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                        registration.ZohoInvoiceId = zohoInvoiceId;
                        registration.InvoiceAmount = 899;
                        registration.InvoiceStatus = "CREATED";
                    }

                    // 3️⃣ Create DIDIT session for all registrations
                    (diditSessionId, diditVerificationUrl, diditAttemptCount) = await _integrationService.CreateDiditSessionInternalAsync(registration);
                    registration.DiditAttemptCount++;

                    registration.DiditSessionId = diditSessionId;
                    registration.DiditVerificationUrl = diditVerificationUrl;


                    // 📧 Send DIDIT verification email automatically
                    if (!string.IsNullOrWhiteSpace(diditVerificationUrl))
                    {
                        var subject = "Complete Your Identity Verification – Tunewave";

                        var body = $@"
Dear {invite.FirstName},

Thank you for completing your registration with Tunewave.

To proceed further, please complete your identity verification by clicking the secure link below:

{diditVerificationUrl}

This verification is mandatory to activate your account.

If you face any issues, please contact our support team.

Best regards,
Tunewave Support Team
";

                        await _emailService.SendAsync(invite.Email, subject, body);
                    }

                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                diditSessionId,
                diditVerificationUrl,
                diditAttemptCount

            );
        }  */




        /*
        public async Task<(bool, string)> Step4Async(RegistrationFinalDto dto)
        {
            var reg = await GetOrCreateRegistration(dto.InviteRequestId);
            reg.AgreeToTerms = dto.AgreeToTerms;
            reg.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return (true, "Registration completed");
        }*/  /*
        public async Task<(bool Success, string Message, int InviteRequestId,
     string? ZohoCustomerId, string? ZohoInvoiceId,
     string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
 Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId;
            string? zohoInvoiceId = null;
            string? diditSessionId = null;
            string? diditVerificationUrl = null;
            int diditAttemptCount = 0;

            try
            {
                var invite = registration.InviteRequest;
                if (invite != null)
                {
                    // 1️⃣ ZOHO CUSTOMER (CREATE ONLY ONCE)
                    if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                    {
                        zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                        registration.ZohoCustomerId = zohoCustomerId;
                        registration.ZohoSyncStatus = "CREATED";
                    }
                    else
                    {
                        zohoCustomerId = registration.ZohoCustomerId;
                    }

                    // 2️⃣ ZOHO INVOICE (ONLY FOR YOUTUBE, CREATE ONCE)
                    if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                        {
                            var invoiceDto = new ZohoInvoiceDto
                            {
                                CustomerId = zohoCustomerId,
                                Notes = "Registration Fee",
                                Items = new List<ZohoInvoiceItemDto>
                        {
                            new ZohoInvoiceItemDto
                            {
                                description = "Tunewave Registration Fee",
                                Quantity = 1,
                                Rate = 899
                            }
                        }
                            };

                            zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                            registration.ZohoInvoiceId = zohoInvoiceId;
                            registration.InvoiceAmount = 899;
                            registration.InvoiceStatus = "CREATED";
                        }
                        else
                        {
                            zohoInvoiceId = registration.ZohoInvoiceId;
                        }
                    }

                    // 3️⃣ DIDIT SESSION
                    (diditSessionId, diditVerificationUrl) = await _integrationService.CreateDiditSessionInternalAsync(registration);

                    // 🔢 GET ATTEMPT COUNT FROM DB
                    var didit = await _db.DiditVerifications
                        .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                    diditAttemptCount = didit?.AttemptCount ?? 0;

                    registration.DiditSessionId = diditSessionId;
                    registration.DiditVerificationUrl = diditVerificationUrl;

                    // 📧 SEND EMAIL BASED ON ATTEMPT COUNT
                    string subject;
                    string body;

                    if (diditAttemptCount < 3)
                    {
                        // Normal attempts 1–3
                        subject = "Complete Your Identity Verification – Tunewave";
                        body = $@"
Dear {invite.FirstName},

Thank you for registering with Tunewave.

Please complete your identity verification using the secure link below:

{diditVerificationUrl}

⚠️ You have used {diditAttemptCount} of 3 allowed attempts.

If you face any issues, please contact our support team.

Best regards,
Tunewave Support Team
";
                    }
                    else
                    {
                        // 4th attempt and beyond → professional message
                        subject = "Identity Verification – Manual Review Required";
                        body = $@"
Dear {invite.FirstName},

You have reached the maximum number of allowed identity verification attempts.

Your verification will now be manually reviewed by our team. 

Please contact our support team if you have any questions or need assistance.

Best regards,
Tunewave Support Team
";
                    }

                    await _emailService.SendAsync(invite.Email, subject, body);
                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                diditSessionId,
                diditVerificationUrl,
                diditAttemptCount
            );
        }
        */   /*
        public async Task<(bool Success, string Message, int InviteRequestId,
    string? ZohoCustomerId, string? ZohoInvoiceId,
    string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId;
            string? zohoInvoiceId = null;
            string? diditSessionId = null;
            string? diditVerificationUrl = null;
            int diditAttemptCount = 1; // First manual attempt

            try
            {
                var invite = registration.InviteRequest;
                if (invite != null)
                {
                    // 1️⃣ ZOHO CUSTOMER (CREATE ONLY ONCE)
                    if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                    {
                        zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                        registration.ZohoCustomerId = zohoCustomerId;
                        registration.ZohoSyncStatus = "CREATED";
                    }
                    else
                    {
                        zohoCustomerId = registration.ZohoCustomerId;
                    }

                    // 2️⃣ ZOHO INVOICE (ONLY FOR YOUTUBE, CREATE ONCE)
                    if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                        {
                            var invoiceDto = new ZohoInvoiceDto
                            {
                                CustomerId = zohoCustomerId,
                                Notes = "Registration Fee",
                                Items = new List<ZohoInvoiceItemDto>
                        {
                            new ZohoInvoiceItemDto
                            {
                                description = "Tunewave Registration Fee",
                                Quantity = 1,
                                Rate = 899
                            }
                        }
                            };

                            zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                            registration.ZohoInvoiceId = zohoInvoiceId;
                            registration.InvoiceAmount = 899;
                            registration.InvoiceStatus = "CREATED";
                        }
                        else
                        {
                            zohoInvoiceId = registration.ZohoInvoiceId;
                        }
                    }

                    // 3️⃣ DIDIT SESSION (FIRST MANUAL ATTEMPT ONLY)
                    if (string.IsNullOrEmpty(registration.DiditSessionId))
                    {
                        (diditSessionId, diditVerificationUrl) = await _integrationService.CreateDiditSessionInternalAsync(registration);
                        registration.DiditSessionId = diditSessionId;
                        registration.DiditVerificationUrl = diditVerificationUrl;
                    }

                    // 4️⃣ SEND EMAIL FOR FIRST ATTEMPT
                    string subject = "Complete Your Identity Verification – Tunewave";
                    string body = $@"
Dear {invite.FirstName},

Thank you for registering with Tunewave.

Please complete your identity verification using the secure link below:

{diditVerificationUrl}

⚠️ This is your first attempt of 3 allowed attempts.

If you face any issues, please contact our support team.

Best regards,
Tunewave Support Team
";

                    await _emailService.SendAsync(invite.Email, subject, body);
                    var diditWhatsAppMessage =
$@"Dear {invite.FirstName},

Please complete your identity verification using the link below:

{diditVerificationUrl}

This verification is mandatory to activate your account.

– Tunewave Team";

                    await _whatsAppService.SendUserOtpAsync(
                        invite.PhoneNumber,
                        diditWhatsAppMessage
                    );
                }
            }
            catch (Exception ex)
            {
                registration.ZohoSyncStatus = "FAILED";
                registration.ZohoSyncError = ex.Message;
            }

            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                diditSessionId,
                diditVerificationUrl,
                diditAttemptCount
            );
        }*//*
        public async Task<(bool Success, string Message, int InviteRequestId,
      string? ZohoCustomerId, string? ZohoInvoiceId,
      string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
  Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            // 🔐 Guard: prevent duplicate Step-4 execution
            if (registration.Status == "Completed")
            {
                var existingDidit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                return (
                    true,
                    "Registration already completed",
                    registration.InviteRequestId,
                    registration.ZohoCustomerId,
                    registration.ZohoInvoiceId,
                    registration.DiditSessionId,
                    registration.DiditVerificationUrl,
                    existingDidit?.AttemptCount ?? 1
                );
            }

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;
            string? zohoInvoiceId = null;
            string? diditSessionId = null;
            string? diditVerificationUrl = null;
            int diditAttemptCount = 1; // ✅ MUST be initialized here

            //int diditAttemptCount;

            try
            {
                var invite = registration.InviteRequest
                    ?? throw new Exception("InviteRequest missing");

                // =========================
                // 1️⃣ DIDIT (FOR ALL USERS)
                // =========================
                if (string.IsNullOrEmpty(registration.DiditSessionId))
                {
                    (diditSessionId, diditVerificationUrl) =
                        await _integrationService.CreateDiditSessionInternalAsync(registration);

                    registration.DiditSessionId = diditSessionId;
                    registration.DiditVerificationUrl = diditVerificationUrl;
                }
                else
                {
                    diditSessionId = registration.DiditSessionId;
                    diditVerificationUrl = registration.DiditVerificationUrl;
                }

                // Get DIDIT attempt count from DB
                var didit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                diditAttemptCount = didit?.AttemptCount ?? 1;

                // =========================
                // 2️⃣ ZOHO (ONLY FOR YOUTUBE)
                // =========================
                if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                {
                    // Zoho Customer
                    if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                    {
                        zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                        registration.ZohoCustomerId = zohoCustomerId;
                        registration.ZohoSyncStatus = "CREATED";
                    }
                    else
                    {
                        zohoCustomerId = registration.ZohoCustomerId;
                    }

                    // Zoho Invoice (create & send ONLY ONCE)
                    if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                    {
                        var invoiceDto = new ZohoInvoiceDto
                        {
                            CustomerId = zohoCustomerId!,
                            Notes = "Registration Fee",
                            Items = new List<ZohoInvoiceItemDto>
                    {
                        new ZohoInvoiceItemDto
                        {
                            description = "Tunewave Registration Fee",
                            Quantity = 1,
                            Rate = 899
                        }
                    }
                        };

                        zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                        await _zohoCrmService.SendInvoiceAsync(zohoInvoiceId);

                        registration.ZohoInvoiceId = zohoInvoiceId;
                        registration.InvoiceAmount = 899;
                        registration.InvoiceStatus = "CREATED";
                    }
                    else
                    {
                        zohoInvoiceId = registration.ZohoInvoiceId;
                    }
                }

                // =========================
                // 3️⃣ EMAIL + WHATSAPP (DIDIT)
                // =========================
                var subject = "Complete Your Identity Verification – Tunewave";
                var body = $@"
Dear {invite.FirstName},

Thank you for registering with Tunewave.

Please complete your identity verification using the secure link below:

{diditVerificationUrl}

⚠️ Attempt {diditAttemptCount} of 3 allowed attempts.

Best regards,
Tunewave Support Team
";

                await _emailService.SendAsync(invite.Email, subject, body);

                var whatsappMessage = $@"
Dear {invite.FirstName},

Please complete your identity verification using the link below:

{diditVerificationUrl}

– Tunewave Team";

                await _whatsAppService.SendUserOtpAsync(invite.PhoneNumber, whatsappMessage);
            }
            catch (Exception ex)
            {
                // Do NOT fail entire registration for DIDIT error
                registration.ZohoSyncError = $"DIDIT error: {ex.Message}";
            }


            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                diditSessionId,
                diditVerificationUrl,
                diditAttemptCount
            );
        }
        */   /*
        public async Task<(bool Success, string Message, int InviteRequestId,
    string? ZohoCustomerId, string? ZohoInvoiceId,
    string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            // 🔐 Guard: prevent duplicate Step-4 execution
            if (registration.Status == "Completed")
            {
                var existingDidit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                return (
                    true,
                    "Registration already completed",
                    registration.InviteRequestId,
                    registration.ZohoCustomerId,
                    registration.ZohoInvoiceId,
                    registration.DiditSessionId,
                    registration.DiditVerificationUrl,
                    existingDidit?.AttemptCount ?? 1
                );
            }

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            string? zohoCustomerId = null;
            string? zohoInvoiceId = null;
            string? diditSessionId = null;
            string? diditVerificationUrl = null;
            int diditAttemptCount = 1; // ✅ MUST be initialized here

            try
            {
                var invite = registration.InviteRequest
                    ?? throw new Exception("InviteRequest missing");

                // =========================
                // 1️⃣ DIDIT (FOR ALL USERS)
                // =========================
                if (string.IsNullOrEmpty(registration.DiditSessionId))
                {
                    (diditSessionId, diditVerificationUrl) =
                        await _integrationService.CreateDiditSessionInternalAsync(registration);

                    registration.DiditSessionId = diditSessionId;
                    registration.DiditVerificationUrl = diditVerificationUrl;
                }
                else
                {
                    diditSessionId = registration.DiditSessionId;
                    diditVerificationUrl = registration.DiditVerificationUrl;
                }

                // Get DIDIT attempt count from DB
                var didit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                diditAttemptCount = didit?.AttemptCount ?? 1;

                // =========================
                // 2️⃣ ZOHO (ONLY FOR YOUTUBE)
                // =========================
                if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                {
                    // Zoho Customer
                    if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                    {
                        zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                        registration.ZohoCustomerId = zohoCustomerId;
                        registration.ZohoSyncStatus = "CREATED";
                    }
                    else
                    {
                        zohoCustomerId = registration.ZohoCustomerId;
                    }

                    // Zoho Invoice (create & send ONLY ONCE)
                    if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                    {
                        var invoiceDto = new ZohoInvoiceDto
                        {
                            CustomerId = zohoCustomerId!,
                            Notes = "Registration Fee",
                            Items = new List<ZohoInvoiceItemDto>
                    {
                        new ZohoInvoiceItemDto
                        {
                            description = "Tunewave Registration Fee",
                            Quantity = 1,
                            Rate = 899
                        }
                    }
                        };

                        zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                        await _zohoCrmService.SendInvoiceAsync(zohoInvoiceId);

                        registration.ZohoInvoiceId = zohoInvoiceId;
                        registration.InvoiceAmount = 899;
                        registration.InvoiceStatus = "CREATED";
                    }
                    else
                    {
                        zohoInvoiceId = registration.ZohoInvoiceId;
                    }
                }

                // =========================
                // 3️⃣ EMAIL + WHATSAPP (DIDIT)
                // =========================
                var subject = "Complete Your Identity Verification – Tunewave";
                var body = $@"
Dear {invite.FirstName},

Thank you for registering with Tunewave.

Please complete your identity verification using the secure link below:

{diditVerificationUrl}

⚠️ Attempt {diditAttemptCount} of 3 allowed attempts.

Best regards,
Tunewave Support Team
";

                await _emailService.SendAsync(invite.Email, subject, body);

                var whatsappMessage = $@"
Dear {invite.FirstName},

Please complete your identity verification using the link below:

{diditVerificationUrl}

– Tunewave Team";

                await _whatsAppService.SendUserOtpAsync(invite.PhoneNumber, whatsappMessage);
            }
            catch (Exception ex)
            {
                // Do NOT fail entire registration for DIDIT error
                registration.ZohoSyncError = $"DIDIT error: {ex.Message}";
            }

            await _db.SaveChangesAsync();

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                diditSessionId,
                diditVerificationUrl,
                diditAttemptCount
            );
        }*/   /*
        public async Task<(bool Success, string Message, int InviteRequestId,
     string? ZohoCustomerId, string? ZohoInvoiceId,
     string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
 Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            // 🔐 Prevent duplicate Step-4 execution
            if (registration.Status == "Completed")
            {
                var existingDidit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                return (
                    true,
                    "Registration already completed",
                    registration.InviteRequestId,
                    registration.ZohoCustomerId,
                    registration.ZohoInvoiceId,
                    registration.DiditSessionId,
                    registration.DiditVerificationUrl,
                    existingDidit?.AttemptCount ?? 1
                );
            }

            registration.AgreeToTerms = dto.AgreeToTerms;
            registration.Status = "Completed";
            registration.UpdatedAt = DateTime.UtcNow;

            int diditAttemptCount = 1;

            try
            {
                var invite = registration.InviteRequest
                    ?? throw new Exception("InviteRequest missing");

                // =========================
                // 1️⃣ DIDIT (FOR ALL USERS)
                // =========================
                if (string.IsNullOrEmpty(registration.DiditSessionId))
                {
                    try
                    {
                        var (sessionId, verificationUrl) =
                            await _integrationService.CreateDiditSessionInternalAsync(registration);

                        registration.DiditSessionId = sessionId;
                        registration.DiditVerificationUrl = verificationUrl;
                    }
                    catch (Exception ex)
                    {
                        registration.DiditSyncError = ex.ToString();
                    }
                }

                // Get DIDIT attempt count from DB
                var didit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());
                diditAttemptCount = didit?.AttemptCount ?? 1;

                // =========================
                // 2️⃣ ZOHO (ONLY FOR YOUTUBE)
                // =========================
                if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                {
                    try
                    {
                        // Zoho Customer
                        if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                        {
                            var zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
                            registration.ZohoCustomerId = zohoCustomerId;
                            registration.ZohoSyncStatus = "CREATED";

                            // Save immediately after customer creation
                            await _db.SaveChangesAsync();
                        }

                        // Zoho Invoice (create & send ONLY ONCE)
                        if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                        {
                            var invoiceDto = new ZohoInvoiceDto
                            {
                                CustomerId = registration.ZohoCustomerId!,
                                Notes = "Registration Fee",
                                Items = new List<ZohoInvoiceItemDto>
                        {
                            new ZohoInvoiceItemDto
                            {
                                description = "Tunewave Registration Fee",
                                Quantity = 1,
                                Rate = 899
                            }
                        }
                            };

                            var zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
                            await _zohoCrmService.SendInvoiceAsync(zohoInvoiceId);

                            registration.ZohoInvoiceId = zohoInvoiceId;
                            registration.InvoiceAmount = 899;
                            registration.InvoiceStatus = "CREATED";

                            // Save immediately after invoice creation
                            await _db.SaveChangesAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        registration.ZohoSyncError = ex.ToString();
                    }
                }

                // =========================
                // 3️⃣ EMAIL + WHATSAPP (DIDIT)
                // =========================
                try
                {
                    if (!string.IsNullOrEmpty(registration.DiditVerificationUrl))
                    {
                        var subject = "Complete Your Identity Verification – Tunewave";
                        var body = $@"
Dear {invite.FirstName},

Thank you for registering with Tunewave.

Please complete your identity verification using the secure link below:

{registration.DiditVerificationUrl}

⚠️ Attempt {diditAttemptCount} of 3 allowed attempts.

Best regards,
Tunewave Support Team
";

                        await _emailService.SendAsync(invite.Email, subject, body);

                        var whatsappMessage = $@"
Dear {invite.FirstName},

Please complete your identity verification using the link below:

{registration.DiditVerificationUrl}

– Tunewave Team";

                        await _whatsAppService.SendUserOtpAsync(invite.PhoneNumber, whatsappMessage);
                    }
                }
                catch (Exception ex)
                {
                    registration.NotificationError = ex.ToString();
                }

                // Final save
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Catch-all for unexpected errors
                registration.GeneralError = ex.ToString();
                await _db.SaveChangesAsync();
            }

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                registration.DiditSessionId,
                registration.DiditVerificationUrl,
                diditAttemptCount
            );
        }*/


        #endregion


        //        public async Task<(bool Success, string Message, int InviteRequestId,
        //         string? ZohoCustomerId, string? ZohoInvoiceId,
        //         string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
        //        Step4Async(RegistrationFinalDto dto)
        //        {
        //            var registration = await _db.Registrations
        //                .Include(r => r.InviteRequest)
        //                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

        //            if (registration == null)
        //                return (false, "Registration not found", dto.InviteRequestId,
        //                    null, null, null, null, 0);

        //            // Prevent duplicate execution
        //            if (registration.Status == "Completed")
        //            {
        //                var existingDidit = await _db.DiditVerifications
        //                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

        //                return (
        //                    true,
        //                    "Registration already completed",
        //                    registration.InviteRequestId,
        //                    registration.ZohoCustomerId,
        //                    registration.ZohoInvoiceId,
        //                    registration.DiditSessionId,
        //                    registration.DiditVerificationUrl,
        //                    existingDidit?.AttemptCount ?? 1
        //                );
        //            }

        //            registration.AgreeToTerms = dto.AgreeToTerms;
        //            registration.Status = "Completed";
        //            registration.UpdatedAt = DateTime.UtcNow;

        //            int diditAttemptCount = 1;

        //            try
        //            {
        //                var invite = registration.InviteRequest
        //                    ?? throw new Exception("InviteRequest missing");

        //                // =========================
        //                // 1️⃣ DIDIT (FOR ALL USERS)
        //                // =========================
        //                if (string.IsNullOrEmpty(registration.DiditSessionId))
        //                {
        //                    try
        //                    {
        //                        var (sessionId, verificationUrl) =
        //                            await _integrationService.CreateDiditSessionInternalAsync(registration);

        //                        registration.DiditSessionId = sessionId;
        //                        registration.DiditVerificationUrl = verificationUrl;
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        registration.DiditSyncError = ex.ToString();
        //                    }
        //                }

        //                var didit = await _db.DiditVerifications
        //                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());
        //                diditAttemptCount = didit?.AttemptCount ?? 1;

        //                // =========================
        //                // 2️⃣ ZOHO (ONLY YOUTUBE)
        //                // =========================
        //                if (!string.IsNullOrWhiteSpace(registration.ApplyingFor) &&
        //                    registration.ApplyingFor.Equals("YouTube", StringComparison.OrdinalIgnoreCase))
        //                {
        //                    try
        //                    {
        //                        // Create Customer
        //                        if (string.IsNullOrEmpty(registration.ZohoCustomerId))
        //                        {
        //                            var zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
        //                            registration.ZohoCustomerId = zohoCustomerId;
        //                            registration.ZohoSyncStatus = "CUSTOMER_CREATED";
        //                        }

        //                        // Create Invoice
        //                        if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
        //                        {
        //                            var invoiceDto = new ZohoInvoiceDto
        //                            {
        //                                CustomerId = registration.ZohoCustomerId!,
        //                                Notes = "Tunewave YouTube Registration Fee",
        //                                Items = new List<ZohoInvoiceItemDto>
        //                        {
        //                            new ZohoInvoiceItemDto
        //                            {
        //                                description = "Tunewave YouTube Registration Fee",
        //                                Quantity = 1,
        //                                Rate = 899
        //                            }
        //                        }
        //                            };

        //                            string? zohoInvoiceId = null;

        //                            try
        //                            {
        //                                zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);
        //                                if (string.IsNullOrEmpty(zohoInvoiceId))
        //                                    throw new Exception("ZohoInvoiceId is NULL");

        //                                /*try
        //                                {
        //                                    await _zohoCrmService.SendInvoiceAsync(zohoInvoiceId);
        //                                }
        //                                catch (Exception exSend)
        //                                {
        //                                    registration.ZohoSyncError += $"\nInvoice email send failed: {exSend}";
        //                                }*/

        //                                registration.ZohoInvoiceId = zohoInvoiceId;
        //                                registration.InvoiceAmount = 899;
        //                                registration.InvoiceStatus = "INVOICE_SENT";
        //                                try
        //                                {
        //                                    await _zohoCrmService.SendInvoiceAsync(zohoInvoiceId, invite.Email);
        //                                    registration.InvoiceStatus = "INVOICE_EMAIL_SENT";
        //                                }
        //                                catch (Exception ex)
        //                                {
        //                                    registration.ZohoSyncError += $" | Invoice Email Error: {ex.Message}";
        //                                }
        //                            }
        //                            catch (Exception exInvoice)
        //                            {
        //                                registration.ZohoSyncError += $"\nInvoice creation failed: {exInvoice}";
        //                            }
        //                        }
        //                    }
        //                    catch (Exception exZoho)
        //                    {
        //                        registration.ZohoSyncError += $"\nZoho block failed: {exZoho}";
        //                    }
        //                }

        //                // =========================
        //                // 3️⃣ EMAIL + WHATSAPP (DIDIT)
        //                // =========================
        //                try
        //                {
        //                    if (!string.IsNullOrEmpty(registration.DiditVerificationUrl))
        //                    {
        //                        var subject = "Complete Your Identity Verification – Tunewave";

        //                        var body = $@"
        //Dear {invite.FirstName},

        //Thank you for registering with Tunewave.

        //Please complete your identity verification using the link below:

        //{registration.DiditVerificationUrl}

        //⚠️ Attempt {diditAttemptCount} of 3 allowed attempts.

        //– Tunewave Team
        //";

        //                        await _emailService.SendAsync(invite.Email, subject, body);

        //                        var whatsappMessage = $@"
        //Dear {invite.FirstName},

        //Complete your identity verification here:
        //{registration.DiditVerificationUrl}

        //– Tunewave Team";

        //                        await _whatsAppService.SendUserOtpAsync(invite.PhoneNumber, whatsappMessage);
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    registration.NotificationError = ex.ToString();
        //                }

        //                await _db.SaveChangesAsync();
        //            }
        //            catch (Exception ex)
        //            {
        //                registration.GeneralError = ex.ToString();
        //                await _db.SaveChangesAsync();
        //            }

        //            return (
        //                true,
        //                "Registration completed successfully",
        //                registration.InviteRequestId,
        //                registration.ZohoCustomerId,
        //                registration.ZohoInvoiceId,
        //                registration.DiditSessionId,
        //                registration.DiditVerificationUrl,
        //                diditAttemptCount
        //            );
        //        }






        public async Task<(bool Success, string Message, int InviteRequestId,
    string? ZohoCustomerId, string? ZohoInvoiceId,
    string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
         Step4Async(RegistrationFinalDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return (false, "Registration not found", dto.InviteRequestId,
                    null, null, null, null, 0);

            var invite = registration.InviteRequest
                ?? throw new Exception("InviteRequest missing");

            // 🚫 Prevent duplicate execution
            if (registration.Status == "Completed")
            {
                var existingDidit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                return (
                    true,
                    "Registration already completed",
                    registration.InviteRequestId,
                    registration.ZohoCustomerId,
                    registration.ZohoInvoiceId,
                    registration.DiditSessionId,
                    registration.DiditVerificationUrl,
                    existingDidit?.AttemptCount ?? 1
                );
            } 

            int diditAttemptCount = 1;

            try
            {
                registration.AgreeToTerms = dto.AgreeToTerms;
                registration.UpdatedAt = DateTime.UtcNow;

                // ==================================================
                // 1️⃣ DIDIT (FOR ALL USERS)
                // ==================================================
                if (string.IsNullOrEmpty(registration.DiditSessionId))
                {
                    try
                    {
                        var (sessionId, verificationUrl) =
                            await _integrationService.CreateDiditSessionInternalAsync(registration);

                        registration.DiditSessionId = sessionId;
                        registration.DiditVerificationUrl = verificationUrl;
                    }
                    catch (Exception ex)
                    {
                        registration.DiditSyncError = ex.ToString();
                    }
                }

                var didit = await _db.DiditVerifications
                    .FirstOrDefaultAsync(x => x.ReferenceId == registration.Id.ToString());

                diditAttemptCount = didit?.AttemptCount ?? 1;

                // ==================================================
                // 2️⃣ ZOHO BOOKS (ONLY FOR YOUTUBE)
                // ==================================================
                if (registration.ApplyingFor?.Equals("YouTube", StringComparison.OrdinalIgnoreCase) == true)
                {
                    try
                    {
                        // ---------- Create Customer ----------
                        if (string.IsNullOrEmpty(registration.ZohoCustomerId))
                        {
                            registration.ZohoCustomerId =
                                await _zohoCrmService.GetZohoCustomerIdAsync(invite);

                            registration.ZohoSyncStatus = "CUSTOMER_CREATED";
                        }

                        // ---------- Create Invoice ----------
                        if (string.IsNullOrEmpty(registration.ZohoInvoiceId))
                        {
                            var invoiceDto = new ZohoInvoiceDto
                            {
                                CustomerId = registration.ZohoCustomerId!,
                                Notes = "Tunewave YouTube Registration Fee",
                                Items = new List<ZohoInvoiceItemDto>
                        {
                            new ZohoInvoiceItemDto
                            {
                                description = "Tunewave YouTube Registration Fee",
                                Quantity = 1,
                                Rate = 899
                            }
                        }
                            };
                           
                            var invoiceId =
                                await _zohoCrmService.CreateInvoiceAsync(invoiceDto, invite);

                            if (string.IsNullOrEmpty(invoiceId))
                                throw new Exception("ZohoInvoiceId is NULL");

                            registration.ZohoInvoiceId = invoiceId;
                            registration.InvoiceAmount = 899;
                            registration.InvoiceStatus = "INVOICE_CREATED";
                            // --- Send the invoice email first ---
                          // await _zohoCrmService.SendInvoiceAsync(invoiceId);

                            // --- Then mark invoice as sent ---
                            await _zohoCrmService.SendInvoiceAsync(invoiceId,invite.Email);
                            await _zohoCrmService.MarkInvoiceAsSentAsync(invoiceId);

                            registration.InvoiceStatus = "INVOICE_SENT_AND_EMAILED";

                            /*await _zohoCrmService.MarkInvoiceAsSentAsync(invoiceId);
                            await Task.Delay(1000); // small delay (important)
                            await _zohoCrmService.SendInvoiceAsync(invoiceId);

                            registration.InvoiceStatus = "INVOICE_SENT_AND_EMAILED";*/

                           
                            // ✅ IMPORTANT: SEND INVOICE EMAIL AUTOMATICALLY
                            //await _zohoCrmService.SendInvoiceAsync(invoiceId, invite.Email);

                           // registration.InvoiceStatus = "INVOICE_EMAIL_SENT";
                        }
                    }
                    catch (Exception exZoho)
                    {
                        registration.ZohoSyncError += $"\nZoho Error: {exZoho}";
                    }
                }

                // ==================================================
                // 3️⃣ DIDIT EMAIL + WHATSAPP
                // ==================================================
                if (!string.IsNullOrEmpty(registration.DiditVerificationUrl))
                {
                    var subject = "Complete Your Identity Verification – Tunewave";

                    var body = $@"
                     Dear {invite.FirstName},
                     
                     Thank you for registering with Tunewave.
                     
                     Please complete your identity verification using the link below:
                     
                     {registration.DiditVerificationUrl}
                     
                     ⚠️ Attempt {diditAttemptCount} of 3 allowed attempts.
                     
                     – Tunewave Team
                     ";
                     
                                         await _emailService.SendAsync(invite.Email, subject, body);
                     
                                         var whatsappMessage = $@"
                     Dear {invite.FirstName},
                     
                     Complete your identity verification here:
                     {registration.DiditVerificationUrl}
                     
                     – Tunewave Team";
                     
                   //  await _whatsAppService.SendUserOtpAsync(invite.PhoneNumber, whatsappMessage);
                }

                // ==================================================
                // 4️⃣ MARK COMPLETED (LAST STEP)
                // ==================================================
                // ==================================================
                // 4️⃣ MARK COMPLETED (LAST STEP)
                // ==================================================
                registration.Status = "Completed";

                // 🔐 INVALIDATE VALIDATION CODE HERE (FINAL POINT)
                invite.IsUsed = true;
                invite.Status = "Completed";
                invite.UpdatedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync();

                /*registration.Status = "Completed";

                await _db.SaveChangesAsync();*/
            }
            catch (Exception ex)
            {
                registration.GeneralError = ex.ToString();
                await _db.SaveChangesAsync();
            }

            return (
                true,
                "Registration completed successfully",
                registration.InviteRequestId,
                registration.ZohoCustomerId,
                registration.ZohoInvoiceId,
                registration.DiditSessionId,
                registration.DiditVerificationUrl,
                diditAttemptCount
            );
        }



        public async Task<object?> GetStatusAsync(int inviteRequestId)
        {
            return await _db.InviteRequests
                .Where(x => x.Id == inviteRequestId)
                .Select(x => new
                {
                    x.Id,
                    x.Status,
                    x.IsOtpVerified
                })
                .FirstOrDefaultAsync();
        }

        private async Task<Registration> GetOrCreateRegistration(int inviteId)
        {
            var reg = await _db.Registrations
                .FirstOrDefaultAsync(x => x.InviteRequestId == inviteId);

            if (reg != null) return reg;

            reg = new Registration { InviteRequestId = inviteId };
            _db.Registrations.Add(reg);
            await _db.SaveChangesAsync();
            return reg;
        }
    }
}
