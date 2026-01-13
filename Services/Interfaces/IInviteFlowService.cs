using Tunewave.API.DTOs;

namespace Tunewave.API.Services.Interfaces
{
    public interface IInviteFlowService
    {
        Task<int> SubmitInviteAsync(InviteRequestViewModel dto, string? panPath);

        Task<(bool Success, string Message)> AdminActionAsync(InviteCodeActionDto dto);
        //Task<(bool Success, string Message)> VerifyInviteCodeAsync(VerifyInviteCodeDto dto);
        Task<(bool Success, string Message, int? InviteRequestId)> VerifyInviteCodeByCodeAsync(string validationCode);

        Task<(bool Success, string Message)> Step1Async(RegistrationStep1Dto dto);

        Task<(bool Success, string Message)> Step2Async(RegistrationStep2Dto dto);

        Task<(bool Success, string Message)> Step3Async(RegistrationStep3Dto dto);
        //Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId, string? ZohoInvoiceId)>
        //Step4Async(RegistrationFinalDto dto);

        //Task<(bool Success, string Message)> Step4Async(RegistrationFinalDto dto);
        //Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId)>
        //Step4Async(RegistrationFinalDto dto);
        Task<(bool Success, string Message, int InviteRequestId, string? ZohoCustomerId, string? ZohoInvoiceId, string? DiditSessionId, string? DiditVerificationUrl, int DiditAttemptCount)>
            Step4Async(RegistrationFinalDto dto);



        Task<object?> GetStatusAsync(int inviteRequestId);
    }
}
