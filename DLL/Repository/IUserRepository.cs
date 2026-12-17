using Domain.Models;


namespace DLL.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User?>> GetAllUsersAsync();
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(string id);
        Task<bool?> EmailExistsAsync(string email);
        Task AddUserAsync(User user);
        void DeleteById(string id);
        Task SaveChangesAsync();
        Task<bool?> ExistByNameAsync(string targetLogin);
        Task<bool?> NameCheckAsync(string targetLogin, string targetPassword);
    }
}
