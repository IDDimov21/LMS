using LMS.Models;

namespace LMS.DAL.Repositories;

public class UserRepository : JsonRepository<User>, IUserRepository
{
    public UserRepository() : base("users.json") { }

    protected override int GetId(User entity) => entity.Id;
    protected override void SetId(User entity, int id) => entity.Id = id;

    public async Task<User?> GetByEmailAsync(string email)
    {
        var users = await GetAllAsync();
        return users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        var users = await GetAllAsync();
        return users.Where(u => u.Role == role);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        var users = await GetAllAsync();
        return users.FirstOrDefault(u => u.Id == id);
    }
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
    Task<User?> GetByIdAsync(int id);
}