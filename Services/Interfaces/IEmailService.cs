using System.Threading.Tasks;

namespace Tunewave.API.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
    }
}
