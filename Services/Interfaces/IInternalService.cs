using Tunewave.API.DTOs.Internal;
using Tunewave.API.DTOs.Notifications;

namespace Tunewave.API.Services.Interfaces
{
    public interface IInternalService
    {
        Task<object> GenerateAgreement(AgreementDto dto);
        Task<object> CreateAccount(AccountDto dto);
        Task SendCredentials(SendCredentialsDto dto);
        Task SendEmail(EmailNotificationDto dto);
        Task SendWhatsApp(WhatsAppNotificationDto dto);
    }
}
