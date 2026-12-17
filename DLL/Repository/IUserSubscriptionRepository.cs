using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models;

namespace DLL.Repository
{
    public interface IUserSubscriptionRepository
    {
        public Task<UserSubscription?> GetByIdAsync(int id);
        public Task<UserSubscription?> GetActiveSubscriptionAsync(string userId);
        public Task CreateAsync(UserSubscription entity);
        public Task UpdateAsync(UserSubscription entity);
        public Task<IEnumerable<UserSubscription>> GetByUserIdAsync(string userId);
        public Task SaveChangesAsync();

    }
}
