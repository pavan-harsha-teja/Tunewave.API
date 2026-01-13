using System.Linq.Expressions;

namespace Tunewave.API.Repository.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T> AddAsync(T entity);  // <-- must return T
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
}
