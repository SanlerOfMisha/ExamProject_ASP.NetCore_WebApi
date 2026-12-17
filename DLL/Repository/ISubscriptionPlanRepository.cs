using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public interface ISubscriptionPlanRepository
    {
        Task<IEnumerable<SubscriptionPlan>> GetAllAsync();
        Task<SubscriptionPlan?> GetByIdAsync(int id);
        Task CreateAsync(SubscriptionPlan entity);
        Task UpdateAsync(SubscriptionPlan entity);
        void Delete(SubscriptionPlan entity);
        Task SaveChangesAsync();
    }
}
