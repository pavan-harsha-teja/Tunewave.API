/*using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.Services.Interfaces; // IEmailService, IIntegrationService
using Tunewave.API.Models; // For Registration

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/webhooks/didit")]
    public class DiditWebhookController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IEmailService _emailService;
        private readonly IIntegrationService _integrationService;

        public DiditWebhookController(AppDbContext db, IEmailService emailService, IIntegrationService integrationService)
        {
            _db = db;
            _emailService = emailService;
            _integrationService = integrationService;
        }

        [HttpPost]
        public async Task<IActionResult> Receive([FromForm] DiditWebhookDto payload)
        {
            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.Id.ToString() == payload.ReferenceId);

            if (registration == null)
                return NotFound("Registration not found");

            var invite = registration.InviteRequest;
            if (invite == null)
                return BadRequest("Invite not found");

            // Increment attempt count (ternary instead of ?? for non-nullable int)
            registration.DiditAttemptCount = registration.DiditAttemptCount > 0
                ? registration.DiditAttemptCount + 1
                : 1;

            string subject;
            string body;

            if (registration.DiditAttemptCount < 3)
            {
                // Create new Didit session automatically
                (string newSessionId, string newVerificationUrl) = await _integrationService.CreateDiditSessionInternalAsync(registration);

                registration.DiditSessionId = newSessionId;
                registration.DiditVerificationUrl = newVerificationUrl;

                subject = "Complete Your Identity Verification – Tunewave";
                body = $@"
Dear {invite.FirstName},

Please complete your identity verification using the secure link below:

{newVerificationUrl}

⚠️ You have used {registration.DiditAttemptCount} of 3 allowed attempts.
";
            }
            else
            {
                subject = "Identity Verification – Manual Review Required";
                body = $@"
Dear {invite.FirstName},

You have reached the maximum number of allowed identity verification attempts.

Your verification will now be manually reviewed by our team.
";
            }

            await _emailService.SendAsync(invite.Email, subject, body);
            await _db.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }

    public class DiditWebhookDto
    {
        public string ReferenceId { get; set; } = null!;
        public string Status { get; set; } = null!;    // e.g., "failed", "completed"
        public string Event { get; set; } = null!;     // e.g., "verification.failed"
    }
}
*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.Services.Interfaces;
using Tunewave.API.Models;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/webhooks/didit")]
    public class DiditWebhookController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IEmailService _emailService;
        private readonly IIntegrationService _integrationService;

        public DiditWebhookController(AppDbContext db, IEmailService emailService, IIntegrationService integrationService)
        {
            _db = db;
            _emailService = emailService;
            _integrationService = integrationService;
        }

        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] DiditWebhookDto payload)
        {
            // Only handle failed verification
            if (payload.Event != "verification.failed")
                return Ok("Ignored");

            var registration = await _db.Registrations
                .Include(r => r.InviteRequest)
                .FirstOrDefaultAsync(r => r.Id.ToString() == payload.ReferenceId);

            if (registration == null)
                return NotFound("Registration not found");

            var invite = registration.InviteRequest;
            if (invite == null)
                return BadRequest("Invite not found");

            // Increment attempt count
            registration.DiditAttemptCount = registration.DiditAttemptCount > 0
                ? registration.DiditAttemptCount + 1
                : 1;

            string subject;
            string body;

            if (registration.DiditAttemptCount < 3)
            {
                // Create new Didit session automatically
                (string newSessionId, string newVerificationUrl) =
                    await _integrationService.CreateDiditSessionInternalAsync(registration);

                registration.DiditSessionId = newSessionId;
                registration.DiditVerificationUrl = newVerificationUrl;

                subject = "Complete Your Identity Verification – Tunewave";
                body = $@"
Dear {invite.FirstName},

Please complete your identity verification using the secure link below:

{newVerificationUrl}

⚠️ You have used {registration.DiditAttemptCount} of 3 allowed attempts.
";
            }
            else
            {
                subject = "Identity Verification – Manual Review Required";
                body = $@"
Dear {invite.FirstName},

You have reached the maximum number of allowed identity verification attempts.

Your verification will now be manually reviewed by our team.
";
            }

            await _emailService.SendAsync(invite.Email, subject, body);
            await _db.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }

    public class DiditWebhookDto
    {
        public string ReferenceId { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Event { get; set; } = null!;
    }
}
