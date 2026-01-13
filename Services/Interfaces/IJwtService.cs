using Tunewave.API.Models;

namespace Tunewave.API.Services.Interfaces;

public interface IJwtService
{
    //string GenerateAdminToken(AdminUser admin);
    string GenerateSuperAdminToken(User admin);

}
