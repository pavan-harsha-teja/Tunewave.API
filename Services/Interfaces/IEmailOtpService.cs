namespace Tunewave.API.Services.Interfaces;

public interface IEmailOtpService
{
    Task SendOtpAsync(string email, string subject, string body);

}
