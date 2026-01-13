using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/integrations")]
    public class IntegrationController : ControllerBase
    {
        private readonly IIntegrationService _integrationService;

        public IntegrationController(IIntegrationService integrationService)
        {
            _integrationService = integrationService;
        }
    }
}
        /*
        // =========================
        // Zoho Customer Creation
        // =========================
        [HttpPost("zoho/customer")]
        public async Task<IActionResult> CreateCustomer([FromForm] ZohoCustomerDto dto)
        {
            // 🔍 STEP 1: Validate model binding
            if (dto == null)
            {
                return BadRequest(new
                {
                    message = "Request body is empty or invalid JSON"
                });
            }

            if (dto.RegistrationId <= 0)
            {
                return BadRequest(new
                {
                    message = "registrationId must be greater than 0"
                });
            }

            try
            {
                // 🔍 STEP 2: Call service
                var result = await _integrationService.CreateZohoCustomer(dto);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                // 🔥 STEP 3: Clear error message
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
        // =========================
        // Zoho Invoice Creation
        // =========================
        [HttpPost("zoho/invoice")]
        public async Task<IActionResult> CreateInvoice([FromForm] ZohoInvoiceDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid payload" });

            if (dto.RegistrationId <= 0)
                return BadRequest(new { message = "registrationId must be greater than 0" });

            try
            {
                var result = await _integrationService.CreateZohoInvoice(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }
        */

        // =========================
        // Didit Session
        // =========================
        /*
        [HttpPost("didit/session")]
        public async Task<IActionResult> CreateDiditSession([FromForm] DiditSessionDto dto)
        {
            if (dto == null || dto.RegistrationId <= 0)
                return BadRequest(new { message = "Valid registrationId required" });

            try
            {
                var result = await _integrationService.CreateDiditSession(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(502, new
                {
                    message = "DIDIT service error",
                    error = ex.Message
                });
            }
        }

        // =========================
        // Retry DIDIT
        // =========================
        [HttpPost("didit/session/retry")]
        public async Task<IActionResult> RetryDiditSession([FromForm] DiditSessionRetryDto dto)
        {
            var result = await _integrationService.RetryDiditSession(dto);
            return Ok(result);
        }

        // =========================
        // DIDIT Webhook
        // =========================
        [HttpPost("didit/webhooks")]
        public async Task<IActionResult> DiditWebhook([FromForm] JsonElement payload)
        {
            var dto = new DiditWebhookDto
            {
                ReferenceId = payload.GetProperty("vendor_data").GetString(),
                Status = payload.GetProperty("status").GetString(),
                Event = payload.GetProperty("event").GetString()
            };

            await _integrationService.HandleDiditWebhook(dto);
            return Ok();
        }

    }
}
     */