using Microsoft.AspNetCore.Http;
using Tunewave.API.DTOs.Admin;
using Tunewave.API.Models;

namespace Tunewave.API.Services.Interfaces;

public interface IAdminService
{
    // ================= INVITES =================

    Task<List<InviteRequest>> GetInvites();
    Task<InviteRequest> GetInviteById(int inviteId);
    Task UpdateInviteStatus(int inviteId, string action);
    Task ResendValidationCode(string email);

    // ================= REGISTRATIONS =================
    Task<List<Registration>> GetRegistrations();
    Task<Registration> GetRegistrationById(int registrationId);

    //Task<List<RegistrationDto>> GetRegistrations();
    //Task<RegistrationDto> GetRegistrationById(int registrationId);
    Task UpdateEkycStatus(int registrationId, bool isVerified);
    Task UploadAgreement(int registrationId, IFormFile file);
    //Task<int> CreateRegistrationAsync(RegisterDto dto);

}
