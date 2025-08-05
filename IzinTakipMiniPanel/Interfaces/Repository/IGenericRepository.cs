using System.Linq.Expressions;

namespace IzinTakipMiniPanel.Interfaces.Repository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task<int> AddAndReturnIdAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task DeleteByIdAsync(int id);
    }
}
