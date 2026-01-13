//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
//using System.Text.Json;
using System.Threading.Tasks;
using Tunewave.API.Data;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Models;
using Tunewave.API.DTOs;

using Tunewave.API.Services.Interfaces;

//using Twilio.Http;


namespace Tunewave.API.Services.Implementations
{
    public class IntegrationService : IIntegrationService
    {
        private readonly AppDbContext _db;
        private readonly ZohoCrmService _zohoCrmService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DiditSettings _diditSettings;
        private readonly IEmailService _emailService;
        // add this

        public IntegrationService(
        AppDbContext db,
        ZohoCrmService zohoCrmService,
        IHttpClientFactory httpClientFactory,
        IOptions<DiditSettings> diditOptions,
        IEmailService emailService)

        {
            _db = db;
            _zohoCrmService = zohoCrmService;
            _httpClientFactory = httpClientFactory;
            _diditSettings = diditOptions.Value;
            _emailService = emailService;


        }
        /*public IntegrationService(AppDbContext db, ZohoCrmService zohoCrmService)
        {
            _db = db;
            _zohoCrmService = zohoCrmService;
        }
        public IntegrationService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        */
        // =========================
        // Zoho Customer (Get / Create)
        // =========================
        public async Task<object> CreateZohoCustomer(ZohoCustomerDto dto)
        {
            // 1️⃣ Find Registration
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(x => x.InviteRequestId == dto.RegistrationId);

            if (registration == null)
                throw new Exception("Registration not found for given InviteRequestId");

            // 2️⃣ If already created, return existing ID
            if (!string.IsNullOrWhiteSpace(registration.ZohoCustomerId))
            {
                return new
                {
                    message = "Zoho customer already exists",
                    inviteRequestId = dto.RegistrationId,
                    zohoCustomerId = registration.ZohoCustomerId
                };
            }

            // 3️⃣ Get InviteRequest details
            var invite = registration.InviteRequest;
            if (invite == null)
                throw new Exception("InviteRequest not found");

            // 4️⃣ Get Zoho Customer ID (SEARCH → CREATE)
            var zohoCustomerId = await _zohoCrmService.GetZohoCustomerIdAsync(invite);
            if (string.IsNullOrWhiteSpace(zohoCustomerId))
                throw new Exception("Unable to get Zoho customer id");

            // 5️⃣ Save Zoho Customer ID
            registration.ZohoCustomerId = zohoCustomerId;
            registration.Status = "ZohoCreated";
            await _db.SaveChangesAsync();

            // 6️⃣ Response
            return new
            {
                message = "Zoho customer synced successfully",
                inviteRequestId = dto.RegistrationId,
                zohoCustomerId
            };
        }

        // =========================
        // Zoho Invoice Creation
        // =========================
        public async Task<object> CreateZohoInvoice(ZohoInvoiceDto dto)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(x => x.InviteRequestId == dto.RegistrationId);

            if (registration == null)
                throw new Exception("Registration not found for given InviteRequestId");

            var zohoCustomerId = registration.ZohoCustomerId;

            if (string.IsNullOrWhiteSpace(zohoCustomerId))
            {
                // create customer first if missing
                await CreateZohoCustomer(new ZohoCustomerDto { RegistrationId = dto.RegistrationId });
                zohoCustomerId = registration.ZohoCustomerId;

                if (string.IsNullOrWhiteSpace(zohoCustomerId))
                    throw new Exception("Cannot create Zoho invoice: Customer ID not found");
            }

            dto.CustomerId = zohoCustomerId;

            var invite = registration.InviteRequest ?? throw new Exception("InviteRequest not found");

            var zohoInvoiceId = await _zohoCrmService.CreateInvoiceAsync(dto, invite);

            if (string.IsNullOrWhiteSpace(zohoInvoiceId))
                throw new Exception("Failed to create Zoho invoice");

            return new
            {
                message = "Zoho invoice created successfully",
                inviteRequestId = dto.RegistrationId,
                zohoInvoiceId
            };
        }
        public async Task<Registration?> GetRegistrationById(int id)
        {
            return await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        /*
        // =========================
        // CREATE DIDIT SESSION
        // =========================
        public async Task<object> CreateDiditSession(DiditSessionDto dto)
        {
            var registration = await GetRegistrationById(dto.RegistrationId);
            if (registration == null || registration.InviteRequest == null)
                throw new Exception("Registration or InviteRequest not found");

            var invite = registration.InviteRequest;
            var client = _httpClientFactory.CreateClient();

            var requestBody = new
            {
                contact_details = new
                {
                    email = invite.Email,
                    phone = invite.PhoneNumber
                },
                expected_details = new
                {
                    first_name = invite.FirstName,
                    last_name = invite.LastName
                },
                workflow_id = _diditSettings.WorkflowId,
                vendor_data = registration.Id.ToString()
            };

            var request = new HttpRequestMessage(
                System.Net.Http.HttpMethod.Post,
                $"{_diditSettings.BaseUrl}/v2/session/"
            );

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("x-api-key", _diditSettings.ApiKey);

            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            
            var json = JsonDocument.Parse(responseBody);
            string verificationUrl = null;

            if (json.RootElement.TryGetProperty("url", out var urlProp))
            {
                verificationUrl = urlProp.GetString(); // ✅ REAL DIDIT KEY
            }
            else if (json.RootElement.TryGetProperty("verification_url", out var v1))
            {
                verificationUrl = v1.GetString();
            }
            else if (json.RootElement.TryGetProperty("link", out var v2))
            {
                verificationUrl = v2.GetString();
            }
            else
            {
                throw new Exception($"DIDIT response does not contain verification URL. Raw: {responseBody}");
            }



            _db.DiditVerifications.Add(new DiditVerification
            {
                ReferenceId = registration.Id.ToString(),
                VerificationUrl = verificationUrl,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            return new
            {
                registrationId = dto.RegistrationId,
                verificationUrl
            };
        }*/

        /*
        public async Task<object> CreateDiditSession(DiditSessionDto dto)
        {
            var registration = await GetRegistrationById(dto.RegistrationId);
            if (registration == null || registration.InviteRequest == null)
                throw new Exception("Registration or InviteRequest not found");

            var referenceId = registration.Id.ToString();

            // 🔍 Get existing DIDIT record
            var didit = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId);

            // 🚫 BLOCK if already exceeded attempts
            if (didit != null && didit.IsBlocked)
                throw new Exception("DIDIT verification blocked. Maximum attempts exceeded.");

            // 🧮 Calculate attempts
            int currentAttempts = didit?.AttemptCount ?? 0;

            if (currentAttempts >= 2)
            {
                if (didit != null)
                {
                    didit.IsBlocked = true;
                    didit.Status = "BLOCKED";
                    didit.UpdatedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }

                throw new Exception("Maximum DIDIT attempts reached. Verification blocked.");
            }

            // ✅ CALL DIDIT API
            var client = _httpClientFactory.CreateClient();

            var requestBody = new
            {
                contact_details = new
                {
                    email = registration.InviteRequest.Email,
                    phone = registration.InviteRequest.PhoneNumber
                },
                expected_details = new
                {
                    first_name = registration.InviteRequest.FirstName,
                    last_name = registration.InviteRequest.LastName
                },
                workflow_id = _diditSettings.WorkflowId,
                vendor_data = referenceId
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_diditSettings.BaseUrl}/v2/session/"
            );

            request.Headers.Add("x-api-key", _diditSettings.ApiKey);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            var json = JsonDocument.Parse(responseBody);
            var verificationUrl = json.RootElement.GetProperty("url").GetString();

            // 💾 SAVE / UPDATE DB
            if (didit == null)
            {
                didit = new DiditVerification
                {
                    ReferenceId = referenceId,
                    AttemptCount = 1,
                    Status = "PENDING",
                    VerificationUrl = verificationUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _db.DiditVerifications.Add(didit);
            }
            else
            {
                didit.AttemptCount += 1;
                didit.VerificationUrl = verificationUrl;
                didit.Status = "PENDING";
                didit.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return new
            {
                registrationId = dto.RegistrationId,
                attempt = didit.AttemptCount,
                verificationUrl
            };
        }*/
        /*public async Task<object> CreateDiditSession(DiditSessionDto dto)
        public async Task<(string SessionId, string VerificationUrl)>
CreateDiditSessionInternalAsync(Registration registration)


        {
            var registration = await GetRegistrationById(dto.RegistrationId);
            if (registration == null || registration.InviteRequest == null)
                throw new Exception("Registration or InviteRequest not found");

            var referenceId = registration.Id.ToString();

            var didit = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId);

            if (didit != null && didit.IsBlocked)
                throw new Exception("DIDIT verification blocked. Maximum attempts exceeded.");

            int currentAttempts = didit?.AttemptCount ?? 0;
            if (currentAttempts >= 3)
            {
                if (didit != null)
                {
                    didit.IsBlocked = true;
                    didit.Status = "BLOCKED";
                    didit.UpdatedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }
                throw new Exception("Maximum DIDIT attempts reached. Verification blocked.");
            }

            var client = _httpClientFactory.CreateClient();
            var requestBody = new
            {
                contact_details = new
                {
                    email = registration.InviteRequest.Email ?? "",
                    phone = registration.InviteRequest.PhoneNumber ?? ""
                },
                expected_details = new
                {
                    first_name = registration.InviteRequest.FirstName ?? "",
                    last_name = registration.InviteRequest.LastName ?? ""
                },
                workflow_id = _diditSettings.WorkflowId,
                vendor_data = referenceId
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_diditSettings.BaseUrl}/v2/session/"
            );

            request.Headers.Add("x-api-key", _diditSettings.ApiKey);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            var json = JsonDocument.Parse(responseBody);

            // 👉 DECLARE HERE
            string diditSessionId = null;
            string verificationUrl = null;

            // Extract session id (ONLY if DIDIT returns it)
            if (json.RootElement.TryGetProperty("id", out var idProp))
            {
                diditSessionId = idProp.GetString();
            }

            // Extract verification url
            if (json.RootElement.TryGetProperty("url", out var urlProp))
            {
                verificationUrl = urlProp.GetString();
            }


            // ✅ Safe URL extraction
            /*string verificationUrl = null;
            if (json.RootElement.TryGetProperty("url", out var urlProp))
                verificationUrl = urlProp.GetString();
            else if (json.RootElement.TryGetProperty("verification_url", out var v1))
                verificationUrl = v1.GetString();
            else if (json.RootElement.TryGetProperty("link", out var v2))
                verificationUrl = v2.GetString();*/
        /*
            if (string.IsNullOrWhiteSpace(verificationUrl))
                throw new Exception($"DIDIT response missing verification URL: {responseBody}");

            // 💾 SAVE / UPDATE DB
            if (didit == null)
            {
                didit = new DiditVerification
                {
                    RegistrationId = dto.RegistrationId,
                    ReferenceId = referenceId,
                    DiditVerificationId = diditSessionId,
                    AttemptCount = 1,
                    Status = "PENDING",
                    VerificationUrl = verificationUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.DiditVerifications.Add(didit);
            }
            else
            {
                didit.AttemptCount += 1;
                didit.VerificationUrl = verificationUrl;
                didit.Status = "PENDING";
                didit.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return new
            {
                registrationId = dto.RegistrationId,
                attempt = didit.AttemptCount,
                verificationUrl
            };
        }*/
        /*
        public async Task<(string SessionId, string VerificationUrl)> CreateDiditSessionInternalAsync(Registration registration)
        {
            if (registration == null || registration.InviteRequest == null)
                throw new Exception("Registration or InviteRequest not found");

            var referenceId = registration.Id.ToString();

            var didit = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId);

            if (didit != null && didit.IsBlocked)
                throw new Exception("DIDIT verification blocked. Maximum attempts exceeded.");

            int currentAttempts = didit?.AttemptCount ?? 0;
            if (currentAttempts >= 3)
            {
                if (didit != null)
                {
                    didit.IsBlocked = true;
                    didit.Status = "BLOCKED";
                    didit.UpdatedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }
                throw new Exception("Maximum DIDIT attempts reached. Verification blocked.");
            }

            var client = _httpClientFactory.CreateClient();
            var requestBody = new
            {
                contact_details = new
                {
                    email = registration.InviteRequest.Email ?? "",
                    phone = registration.InviteRequest.PhoneNumber ?? ""
                },
                expected_details = new
                {
                    first_name = registration.InviteRequest.FirstName ?? "",
                    last_name = registration.InviteRequest.LastName ?? ""
                },
                workflow_id = _diditSettings.WorkflowId,
                vendor_data = referenceId
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_diditSettings.BaseUrl}/v2/session/"
            );

            request.Headers.Add("x-api-key", _diditSettings.ApiKey);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            var json = JsonDocument.Parse(responseBody);

            string diditSessionId = null;
            string verificationUrl = null;

            if (json.RootElement.TryGetProperty("id", out var idProp))
                diditSessionId = idProp.GetString();

            if (json.RootElement.TryGetProperty("url", out var urlProp))
                verificationUrl = urlProp.GetString();

            if (string.IsNullOrWhiteSpace(verificationUrl))
                throw new Exception($"DIDIT response missing verification URL: {responseBody}");

            if (didit == null)
            {
                didit = new DiditVerification
                {
                    RegistrationId = registration.Id,
                    ReferenceId = referenceId,
                    DiditVerificationId = diditSessionId,
                    AttemptCount = 1,
                    Status = "PENDING",
                    VerificationUrl = verificationUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.DiditVerifications.Add(didit);
            }
            else
            {
                didit.AttemptCount += 1;
                didit.VerificationUrl = verificationUrl;
                didit.Status = "PENDING";
                didit.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return (diditSessionId, verificationUrl);
        }

        */

        // =========================
        // RETRY DIDIT
        // =========================
        /*public async Task<object> RetryDiditSession(DiditSessionRetryDto dto)
        {
            var registration = await GetRegistrationById(dto.RegistrationId);
            if (registration == null)
                throw new Exception("Registration not found");

            var url = await CreateDiditSessionByReference(registration.Id.ToString());

            return new
            {
                registrationId = dto.RegistrationId,
                verificationUrl = url
            };
        }*/
        public async Task<(string? SessionId, string? VerificationUrl)> CreateDiditSessionInternalAsync(Registration registration)
        {
            if (registration == null || registration.InviteRequest == null)
                throw new Exception("Registration or InviteRequest not found");

            var referenceId = registration.Id.ToString();

            var didit = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == referenceId);

            int currentAttempts = didit?.AttemptCount ?? 0;

            // ✅ Only create new DIDIT session if attempts < 3
            if (currentAttempts >= 3)
            {
                // Return nulls, Step4 will handle the manual verification email
                return (null, null);
            }

            var client = _httpClientFactory.CreateClient();
            var requestBody = new
            {
                contact_details = new
                {
                    email = registration.InviteRequest.Email ?? "",
                    phone = registration.InviteRequest.PhoneNumber ?? ""
                },
                expected_details = new
                {
                    first_name = registration.InviteRequest.FirstName ?? "",
                    last_name = registration.InviteRequest.LastName ?? ""
                },
                workflow_id = _diditSettings.WorkflowId,
                vendor_data = referenceId
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_diditSettings.BaseUrl}/v2/session/"
            );

            request.Headers.Add("x-api-key", _diditSettings.ApiKey);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            var json = JsonDocument.Parse(responseBody);

            string? diditSessionId = null;
            string? verificationUrl = null;

            if (json.RootElement.TryGetProperty("id", out var idProp))
                diditSessionId = idProp.GetString();

            if (json.RootElement.TryGetProperty("url", out var urlProp))
                verificationUrl = urlProp.GetString();

            // Save / update DB
            if (didit == null)
            {
                didit = new DiditVerification
                {
                    RegistrationId = registration.Id,
                    ReferenceId = referenceId,
                    DiditVerificationId = diditSessionId,
                    AttemptCount = 1,
                    Status = "PENDING",
                    VerificationUrl = verificationUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.DiditVerifications.Add(didit);
            }
            else
            {
                didit.AttemptCount += 1;
                didit.VerificationUrl = verificationUrl;
                didit.Status = "PENDING";
                didit.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return (diditSessionId, verificationUrl);
        }

        public async Task<string> CreateDiditSessionByReference(string referenceId)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.Id.ToString() == referenceId);

            if (registration == null)
                throw new Exception("Registration not found");

            var (sessionId, verificationUrl) = await CreateDiditSessionInternalAsync(registration);
            return verificationUrl;
        }
        public async Task<object> RetryDiditSession(DiditSessionRetryDto dto)
        {
            var registration = await GetRegistrationById(dto.RegistrationId);
            var (sessionId, verificationUrl) = await CreateDiditSessionInternalAsync(registration);

            return new
            {
                registrationId = dto.RegistrationId,
                sessionId,
                verificationUrl
            };
        }

        /*
        public async Task<object> RetryDiditSession(DiditSessionRetryDto dto)
        {
            return await CreateDiditSession(new DiditSessionDto
            {
                RegistrationId = dto.RegistrationId
            });
        }
        */

        /*
        // =========================
        // WEBHOOK
        // =========================
        public async Task HandleDiditWebhook(DiditWebhookDto dto)
        {
            var session = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == dto.ReferenceId);

            if (session == null) return;

            session.Status = dto.Status;
            session.EventType = dto.Event;
            session.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();*/
        public async Task HandleDiditWebhook(DiditWebhookDto dto)
        {
            var session = await _db.DiditVerifications
                .FirstOrDefaultAsync(x => x.ReferenceId == dto.ReferenceId);

            if (session == null) return;

            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.Id.ToString() == dto.ReferenceId);

            if (registration?.InviteRequest == null) return;

            var email = registration.InviteRequest.Email;

            switch (dto.Status.ToLower())
            {
                case "completed":
                case "verified":
                    session.Status = "COMPLETED";
                    break;

                case "failed":
                    session.Status = "FAILED";

                    if (session.AttemptCount < 4)
                    {
                        await SendTryAgainEmail(email, session.AttemptCount);
                    }
                    else
                    {
                        session.IsBlocked = true;
                        session.Status = "BLOCKED";

                        await SendBlockedEmail(email);
                    }
                    break;

                default:
                    session.Status = dto.Status.ToUpper();
                    break;
            }

            session.EventType = dto.Event;
            session.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }
        private async Task SendTryAgainEmail(string toEmail, int attempt)
        {
            var subject = "Verification Attempt Failed – Please Try Again";

            var body = $@"
Dear User,

We noticed that your identity verification attempt was unsuccessful.

Attempt Used: {attempt} of 3

You may log in and try again to complete the verification process.

If you need assistance, please contact our support team.

Best regards,
Tunewave Support Team
";

            await _emailService.SendAsync(toEmail, subject, body);
        }

        private async Task SendBlockedEmail(string toEmail)
        {
            var subject = "Verification Attempts Completed – Account Blocked";

            var body = @"
Dear User,

You have reached the maximum number of allowed identity verification attempts.

For security reasons, your account has been temporarily blocked.

Please contact our support team to proceed further.

Best regards,
Tunewave Support Team
";

            await _emailService.SendAsync(toEmail, subject, body);
        }


    }
}
