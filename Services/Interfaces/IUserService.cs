using Tunewave.API.DTOs;
using Tunewave.API.Models;

namespace Tunewave.API.Services.Interfaces;

public interface IUserService
{
    Task<User> CreateAsync(UserDto vm);
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
}
