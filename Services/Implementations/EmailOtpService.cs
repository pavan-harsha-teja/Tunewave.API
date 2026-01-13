using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Tunewave.API.Models;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations;

public class EmailOtpService : IEmailOtpService
{
    private readonly SmtpSettings _smtp;

    public EmailOtpService(IOptions<SmtpSettings> smtpOptions)
    {
        _smtp = smtpOptions.Value;
    }

    public async Task SendOtpAsync(string toEmail, string subject, string body)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_smtp.FromEmail, "Tunewave"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true // ✅ REQUIRED
        };

        mailMessage.To.Add(toEmail);

        var smtpClient = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            Credentials = new NetworkCredential(
                _smtp.UserName,
                _smtp.Password
            ),
            EnableSsl = _smtp.EnableSsl
        };

        await smtpClient.SendMailAsync(mailMessage);
    }
}
