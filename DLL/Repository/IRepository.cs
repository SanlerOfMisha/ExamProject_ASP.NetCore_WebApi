using Domain.Models;
using System.Linq.Expressions;

namespace DLL.Repository
{
    public interface IRepository<T, F>
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<IEnumerable<T>> GetAllPublishedAsync();
        public Task CreateAsync(T entity);
        public Task UpdateAsync(T entity);
        public void Delete(T entity);
        public Task<T?> GetByIdAsync(int id);
        public Task SaveChangesAsync();
        public Task<IEnumerable<T>> SearchAsync(F Filter);
        Task<IEnumerable<T>> SearchByConditionAsync(Expression<Func<T, bool>> predicate);
    }
}
