using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }

        public async Task<bool?> ExistByNameAsync(string targetLogin) => await _appDbContext.Users.
            AnyAsync(u => string.Equals(u.UserName!.ToLower(), targetLogin.ToLower()));

        public async Task<bool?> NameCheckAsync(string targetLogin, string targetPassword) => await _appDbContext.Users.
            AnyAsync(u => string.Equals(u.UserName!.ToLower(), targetLogin.ToLower()) 
            && string.Equals(u.PasswordHash, targetPassword));
        
        public async Task AddUserAsync(User user) => await _appDbContext.AddAsync(user);

        public void DeleteById(string id)
        {
            var data = _appDbContext.Users.FirstOrDefault(u => u.Id == id);
            if (data != null)
            {
                _appDbContext.Users.Remove(data);
            }
        }

        public async Task<IEnumerable<User?>> GetAllUsersAsync() => await _appDbContext.Users.ToListAsync();


        public async Task<User?> GetByIdAsync(string id) => await _appDbContext.Users.Where(u => u.Id == id).FirstAsync();


        public async Task<User?> GetByEmailAsync(string email) => await _appDbContext.Users.FirstOrDefaultAsync(u => string.Equals(u.Email!.ToLower(), email.ToLower()));

        public async Task<bool?> EmailExistsAsync(string email) => await _appDbContext.Users.AnyAsync(u => string.Equals(u.Email!.ToLower(), email.ToLower()));

        public async Task SaveChangesAsync() => await _appDbContext.SaveChangesAsync();

        
    }
}
