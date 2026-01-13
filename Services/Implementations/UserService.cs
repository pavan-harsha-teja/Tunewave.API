using AutoMapper;
using Tunewave.API.DTOs;
using Tunewave.API.Models;
using Tunewave.API.Repository.Interfaces;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations;

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _repository;
    private readonly IMapper _mapper;

    public UserService(IGenericRepository<User> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<User> CreateAsync(UserDto vm)
    {
        var entity = _mapper.Map<User>(vm);
        return await _repository.AddAsync(entity); // <-- now returns User
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
