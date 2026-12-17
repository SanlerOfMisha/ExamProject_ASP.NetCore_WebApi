using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken refreshToken)
        {
            context.Add(refreshToken);
            await context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string hash)
        {
            return await context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash);
        }

        public async Task RevokeAsync(string hash)
        {
            var refreshToken = await context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash);
            if (refreshToken != null)
            {
                refreshToken.RevokeAtUtc = DateTime.UtcNow;
                context.Update(refreshToken);
                await context.SaveChangesAsync();
            }
            await Task.CompletedTask;
        
        
        }

        public async Task<bool> RotateToken(string oldTokenHask, string newHash)
        {
            var count = await context.RefreshTokens.Where(x => x.TokenHash == oldTokenHask
            && x.RevokeAtUtc == null
            && x.ExpiresAtUtc > DateTime.UtcNow)
                .ExecuteUpdateAsync(x => x.SetProperty(y => y.TokenHash, newHash));
            return count > 0;
        }
    }
}
