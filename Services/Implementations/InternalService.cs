using Tunewave.API.DTOs.Internal;
using Tunewave.API.DTOs.Notifications;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations
{
    public class InternalService : IInternalService
    {
        private readonly IEmailOtpService _emailService;
        private readonly IWhatsAppService _whatsAppService;

        public InternalService(
            IEmailOtpService emailService,
            IWhatsAppService whatsAppService)
        {
            _emailService = emailService;
            _whatsAppService = whatsAppService;
        }

        public async Task<object> GenerateAgreement(AgreementDto dto)
        {
            return await Task.FromResult(new
            {
                message = "Agreement generated successfully",
                registrationId = dto.RegistrationId,
                status = "AGREEMENT_GENERATED"
            });
        }

        public async Task<object> CreateAccount(AccountDto dto)
        {
            return await Task.FromResult(new
            {
                message = "Account created successfully",
                userId = dto.UserId,
                role = "TunewaveUser",
                status = "ACCOUNT_CREATED"
            });
        }

        public async Task SendCredentials(SendCredentialsDto dto)
        {
            var message =
$@"🎉 Welcome to Tunewave!
👤 User ID: {dto.UserId}
🔐 Please use the secure link sent to your email to set your password.
If you did not request this, please contact Tunewave support.";

            await _emailService.SendOtpAsync("user@email.com", "Tunewave – Account Created", message);
            await _whatsAppService.SendAdminNotificationAsync(message);
        }

        public async Task SendEmail(EmailNotificationDto dto)
        {
            await _emailService.SendOtpAsync(dto.To, "Tunewave Notification", dto.Message);
        }

        public async Task SendWhatsApp(WhatsAppNotificationDto dto)
        {
            await _whatsAppService.SendUserOtpAsync(dto.Phone, dto.Message);
        }
    }
}
