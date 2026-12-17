using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DLL.Repository
{
    public interface ICommentRepository<T>
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task CreateAsync(T entity);
        public Task UpdateAsync(T entity);
        public void Delete(T entity);
        public Task<T?> GetByIdAsync(int id);
        public Task SaveChangesAsync();
        public Task<T?> GetByIdForUpdateAsync(int id);
    }
}
