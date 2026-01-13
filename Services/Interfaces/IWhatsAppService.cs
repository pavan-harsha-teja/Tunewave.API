namespace Tunewave.API.Services.Interfaces
{
    public interface IWhatsAppService
    {
        Task SendAdminNotificationAsync(string message);
        Task SendUserOtpAsync(string phoneNumber, string otp);
        Task SendMessageAsync(string phoneNumber, string message);


    }
}
