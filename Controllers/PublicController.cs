using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Data;
using Tunewave.API.DTOs;
using Tunewave.API.Helpers;
using Tunewave.API.Models;
using Tunewave.API.Services.Implementations;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/public")]
    public class InviteFlowController : ControllerBase
    {
        private readonly IInviteFlowService _inviteService;
        private readonly IFileUploadHelper _fileHelper;
        private readonly AppDbContext _context;
        private readonly ZohoCrmService _zohoCrmService;
        // ✅ Inject DbContext


        public InviteFlowController(
            IInviteFlowService inviteService,
            IFileUploadHelper fileHelper,
            AppDbContext context,
            ZohoCrmService zohoCrmService)   // Inject here

        {
            _inviteService = inviteService;
            _fileHelper = fileHelper;
            _context = context;
            _zohoCrmService = zohoCrmService;


        }

        // =====================================================
        // 1️⃣ SUBMIT INVITE REQUEST
        // =====================================================
        [HttpPost("invite-request")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubmitInvite(
            [FromForm] InviteRequestViewModel dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? panPath = null;

            if (dto.PanCardFile != null)
                panPath = await _fileHelper.SavePanCardAsync(dto.PanCardFile);

            var inviteId = await _inviteService
                .SubmitInviteAsync(dto, panPath);

            return Ok(new
            {
                inviteRequestId = inviteId,
                status = "PendingAdminApproval",
                message = "Invite submitted successfully"
            });
        }

        // =====================================================
        // 2️⃣ ADMIN APPROVE / REJECT / OTP VERIFY
        // =====================================================
        /*[HttpPost("invite/action")]
        public async Task<IActionResult> InviteAction(
            [FromBody] InviteCodeActionDto dto)
        {
            var result = await _inviteService.AdminActionAsync(dto);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(new
            {
                success = true,
                message = result.Message
            });
        }
        */
        // =====================================================
        // 3️⃣ REGISTRATION STEP 1 – BASIC DETAILS
        // =====================================================
        // POST /api/public/invite-request/verify
        /* [HttpPost("invite-request/verify")]
         public async Task<IActionResult> VerifyInviteCode(
             [FromForm] VerifyInviteCodeDto dto)
         {
             if (dto.InviteRequestId <= 0 || string.IsNullOrWhiteSpace(dto.ValidationCode))
                 return BadRequest("InviteRequestId and ValidationCode are required");

             var result = await _inviteService.VerifyInviteCodeAsync(dto);

             if (!result.Success)
                 return BadRequest(new { message = result.Message });

             return Ok(new
             {
                 success = true,
                 message = result.Message
             });
         }*/
        [HttpGet("invite-request/validate")]
        public async Task<IActionResult> ValidateInviteCode([FromQuery] ValidateInviteCodeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ValidationCode))
                return BadRequest(new { message = "ValidationCode is required" });

            var result = await _inviteService.VerifyInviteCodeByCodeAsync(dto.ValidationCode);

            if (!result.Success)
                return BadRequest(new { message = result.Message, InviteRequestId = result.InviteRequestId });

            return Ok(new
            {
                success = true,
                InviteRequestId = result.InviteRequestId,
                message = result.Message
            });
        }


        [HttpPost("registration/step1")]
        public async Task<IActionResult> Step1(
            [FromForm] RegistrationStep1Dto dto)
        {
            var result = await _inviteService.Step1Async(dto);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // =====================================================
        // 4️⃣ REGISTRATION STEP 2 – ARTIST INFO
        // =====================================================
        [HttpPost("registration/step2")]
        public async Task<IActionResult> Step2([FromForm] RegistrationStep2Dto dto)
        {
            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.InviteRequestId == dto.InviteRequestId);

            if (registration == null)
                return NotFound("Invite request not found.");

            registration.ApplyingFor = dto.ApplyingFor;

            if (dto.ApplyingFor == "Artist")
            {
                registration.ArtistType = dto.ArtistType;
                registration.ArtistBandPublicName = dto.ArtistBandPublicName;

                registration.LabelName = null;
                registration.LabelRepresentativeName = null;
                registration.ChannelName = null;
                registration.ChannelURL = null;
                registration.EmailIDLinkedwithchannel = null;
                registration.ChannelLinkedEmail = null;
            }
            else if (dto.ApplyingFor == "Label")
            {
                registration.LabelName = dto.LabelName;
                registration.LabelRepresentativeName = dto.LabelRepresentativeName;

                registration.ArtistType = null;
                registration.ArtistBandPublicName = null;
                registration.ChannelName = null;
                registration.ChannelURL = null;
                registration.EmailIDLinkedwithchannel = null;
                registration.ChannelLinkedEmail = null;
            }
            else if (dto.ApplyingFor == "YouTube")
            {
                registration.ChannelName = dto.ChannelName;
                registration.ChannelURL = dto.ChannelURL;
                registration.EmailIDLinkedwithchannel = dto.EmailIDLinkedwithchannel;
                //registration.ChannelLinkedEmail = dto.ChannelLinkedEmail;

                registration.ArtistType = null;
                registration.ArtistBandPublicName = null;
                registration.LabelName = null;
                registration.LabelRepresentativeName = null;
            }

            registration.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok("Step 2 completed successfully");
        }



        /*[HttpPost("registration/step2")]
        public async Task<IActionResult> Step2(
            [FromBody] RegistrationStep2Dto dto)
        {
            var result = await _inviteService.Step2Async(dto);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
        */
        // =====================================================
        // 5️⃣ REGISTRATION STEP 3 – DOCUMENT INFO
        // =====================================================


        [HttpPost("registration/step3")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Step3([FromForm] RegistrationStep3Dto dto)
        {
            var result = await _inviteService.Step3Async(dto);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }


        // =====================================================
        // 6️⃣ REGISTRATION STEP 4 – FINAL SUBMIT
        // =====================================================
        [HttpPost("registration/step4")]
     
        public async Task<IActionResult> Step4(
            [FromForm] RegistrationFinalDto dto)
        {
            var result = await _inviteService.Step4Async(dto);

            if (!result.Success)
                return BadRequest(new
                {
                    inviteRequestId = result.InviteRequestId,
                    message = result.Message
                });

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                inviteRequestId = result.InviteRequestId,
                zohoCustomerId = result.ZohoCustomerId,
                zohoInvoiceId = result.ZohoInvoiceId, // null for non-YouTube
                diditSessionId = result.DiditSessionId,   // DIDIT for all
                diditVerificationUrl = result.DiditVerificationUrl,
                diditAttemptCount = result.DiditAttemptCount


                //inviteRequestId = result.InviteRequestId,
                //zohoCustomerId = result.ZohoCustomerId,
                //message = result.Message
            });

        }

        // =====================================================
        // 7️⃣ GET REGISTRATION STATUS
        // =====================================================
        [HttpGet("registration/status/{inviteRequestId}")]
        public async Task<IActionResult> GetStatus(int inviteRequestId)
        {
            var status = await _inviteService.GetStatusAsync(inviteRequestId);
            if (status == null)
                return NotFound("Invite not found");

            return Ok(status);
        }
    }
}
