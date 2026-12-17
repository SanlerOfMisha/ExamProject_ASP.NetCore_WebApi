using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public class UserSubscriptionRepository : IUserSubscriptionRepository
    {
        private readonly AppDbContext context;

        public UserSubscriptionRepository(AppDbContext _context)
        {
            context = _context;
        }

        public async Task CreateAsync(UserSubscription entity) => await context.UserSubscriptions.AddAsync(entity);
        public async Task<UserSubscription?> GetActiveSubscriptionAsync(string userId) => await context.UserSubscriptions
            .Include(us => us.SubscriptionPlan)
            .FirstOrDefaultAsync(us =>
            us.UserId == userId &&
            us.ExpiresAtUtc > DateTime.UtcNow);
        public async Task<UserSubscription?> GetByIdAsync(int id) => await context.UserSubscriptions.Include(us => us.SubscriptionPlan).FirstOrDefaultAsync(us => us.Id == id);
        public async Task<IEnumerable<UserSubscription>> GetByUserIdAsync(string userId)=> await context.UserSubscriptions
                    .Include(us => us.SubscriptionPlan)
                    .Where(us => us.UserId == userId)
                    .ToListAsync();
        public async Task SaveChangesAsync() => await context.SaveChangesAsync();

        public async Task UpdateAsync(UserSubscription entity)
        {
            var existingUserSub = await context.UserSubscriptions.FirstOrDefaultAsync(us => us.Id == entity.Id);

            if (existingUserSub != null)
            {
                context.Entry(existingUserSub)
                    .CurrentValues.SetValues(entity);
            }
        }
    }
}
