using Microsoft.AspNetCore.Mvc;
using Tunewave.API.DTOs;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/superadmin/auth")]
    public class SuperAdminAuthController : ControllerBase
    {
        private readonly ISuperAdminAuthService _authService;
        private const string SUPERADMIN_EMAIL = "admin@forms.tunewavein";

        public SuperAdminAuthController(ISuperAdminAuthService authService)
        {
            _authService = authService;
        }

        // =================== LOGIN ===================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] AdminLoginDto dto)
        {
            if (!dto.Email.Equals(SUPERADMIN_EMAIL, System.StringComparison.OrdinalIgnoreCase))
                return Unauthorized(new { message = "Unauthorized email" });

            var result = await _authService.LoginAsync(dto);
            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new
            {
                token = result.Token,
                message = result.Message
            });
        }
    }
}
