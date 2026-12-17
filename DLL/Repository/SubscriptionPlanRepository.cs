using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public class SubscriptionPlanRepository : ISubscriptionPlanRepository
    {
        private readonly AppDbContext context;
        public SubscriptionPlanRepository(AppDbContext _context)
        {
            context = _context;
        }
        public async Task CreateAsync(SubscriptionPlan entity) => await context.SubscriptionPlans.AddAsync(entity);

        public void Delete(SubscriptionPlan entity) => context.SubscriptionPlans.Remove(entity);

        public async Task<IEnumerable<SubscriptionPlan>> GetAllAsync() => await context.SubscriptionPlans.ToListAsync();

        public async Task<SubscriptionPlan?> GetByIdAsync(int id) => await context.SubscriptionPlans.FirstOrDefaultAsync(sp => sp.Id == id);

        public async Task SaveChangesAsync() => await context.SaveChangesAsync();

        public async Task UpdateAsync(SubscriptionPlan entity)
        {
            var existingSubPlan = await context.SubscriptionPlans.FirstOrDefaultAsync(sp => sp.Id == entity.Id);

            if (existingSubPlan != null)
            {
                context.Entry(existingSubPlan)
                    .CurrentValues.SetValues(entity);
            }
        }
    }
}
