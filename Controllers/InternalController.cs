using Microsoft.AspNetCore.Mvc;
using Tunewave.API.DTOs.Internal;
using Tunewave.API.DTOs.Notifications;

using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/internal")]
    public class InternalController : ControllerBase
    {
        private readonly IInternalService _internalService;

        public InternalController(IInternalService internalService)
        {
            _internalService = internalService;
        }

        [HttpPost("agreements/generate")]
        public async Task<IActionResult> GenerateAgreement([FromForm] AgreementDto dto)
        {
            var result = await _internalService.GenerateAgreement(dto);
            return Ok(result);
        }

        [HttpPost("accounts/create")]
        public async Task<IActionResult> CreateAccount([FromForm] AccountDto dto)
        {
            var result = await _internalService.CreateAccount(dto);
            return Ok(result);
        }

        [HttpPost("accounts/send-credentials")]
        public async Task<IActionResult> SendCredentials([FromForm] SendCredentialsDto dto)
        {
            await _internalService.SendCredentials(dto);
            return Ok(new { message = "Credentials sent successfully." });
        }

        [HttpPost("notifications/email")]
        public async Task<IActionResult> SendEmail([FromForm] EmailNotificationDto dto)
        {
            await _internalService.SendEmail(dto);
            return Ok(new { message = "Email sent successfully." });
        }

        [HttpPost("notifications/whatsapp")]
        public async Task<IActionResult> SendWhatsApp([FromForm] WhatsAppNotificationDto dto)
        {
            await _internalService.SendWhatsApp(dto);
            return Ok(new { message = "WhatsApp sent successfully." });
        }
    }
}
