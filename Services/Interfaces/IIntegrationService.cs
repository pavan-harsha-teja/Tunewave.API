using System.Threading.Tasks;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Models;

namespace Tunewave.API.Services.Interfaces
{
    public interface IIntegrationService
    {
        // Zoho CRM – Customer only
        Task<object> CreateZohoCustomer(ZohoCustomerDto dto);
        Task<object> CreateZohoInvoice(ZohoInvoiceDto dto);
        //Task<object> CreateDiditSession(DiditSessionDto dto);               // required
        Task<object> RetryDiditSession(DiditSessionRetryDto dto);           // required

        // Optional: helper methods
        Task<Registration> GetRegistrationById(int registrationId);
        //Task<string> CreateDiditSessionByReference(string referenceId);

        // Didit
       // Task<(string SessionId, string VerificationUrl)> CreateDiditSessionInternalAsync(Registration registration);
        Task<(string SessionId, string VerificationUrl)> CreateDiditSessionInternalAsync(Registration registration);
        Task<string> CreateDiditSessionByReference(string referenceId);


        Task HandleDiditWebhook(DiditWebhookDto dto);
    }
}
