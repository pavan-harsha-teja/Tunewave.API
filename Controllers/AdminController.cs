using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tunewave.API.Services.Implementations;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers;
[ApiController]
[Authorize(
    AuthenticationSchemes = "Bearer",
    Roles = "Admin,SuperAdmin"
)]
/*[Authorize(AuthenticationSchemes = "Bearer")]
[ApiController]*/
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    //private readonly IEmailService _emailService;


    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
        //_emailService = emailService;

    }

    // ================= INVITE =================

    // GET /api/invite
    [HttpGet("invite")]
    public async Task<IActionResult> GetInvites()
        => Ok(await _adminService.GetInvites());

    // GET /api/invite/{id}
    [HttpGet("invite/{id}")]
    public async Task<IActionResult> GetInviteById(int id)
        => Ok(await _adminService.GetInviteById(id));

    // POST /api/invite/{id}?action=accept|reject
    [HttpPost("invite/{id}")]
    public async Task<IActionResult> InviteAction(
    int id,
    [FromForm] string action)
    {
        if (action == "accept")
            await _adminService.UpdateInviteStatus(id, "Accepted");
        else if (action == "reject")
            await _adminService.UpdateInviteStatus(id, "Rejected");
        else
            return BadRequest("Invalid action");

        return Ok(new { message = $"Invite {action}ed successfully." });
    }


    // POST /api/invite/{email}/resend-validation-code
    [HttpPost("invite/{email}/resend-validation-code")]
    public async Task<IActionResult> ResendCode(string email)
    {
        await _adminService.ResendValidationCode(email);
        return Ok(new { message = "Validation code resent successfully." });
    }

    // ================= REGISTRATION =================

    // GET /api/registrations
    [HttpGet("registrations")]
    public async Task<IActionResult> GetRegistrations()
        => Ok(await _adminService.GetRegistrations());

    // GET /api/registrations/{id}
    [HttpGet("registrations/{id}")]
    public async Task<IActionResult> GetRegistration(int id)
        => Ok(await _adminService.GetRegistrationById(id));

    // POST /api/registration/{id}?ekyc=yes|no
    [HttpPost("registration/{id}")]
    public async Task<IActionResult> UpdateEkyc(int id, [FromForm] string ekyc)
    {
        if (ekyc != "yes" && ekyc != "no")
            return BadRequest("ekyc must be yes or no");

        await _adminService.UpdateEkycStatus(id, ekyc == "yes");
        return Ok(new { message = "eKYC updated successfully." });
    }

    // POST /api/registration/{id}/agreement
    [HttpPost("registration/{id}/agreement")]
    public async Task<IActionResult> UploadAgreement(int id, IFormFile file)
    {
        if (file == null)
            return BadRequest("Agreement file is required");

        await _adminService.UploadAgreement(id, file);
        return Ok(new { message = "Agreement uploaded successfully." });
    }
}
