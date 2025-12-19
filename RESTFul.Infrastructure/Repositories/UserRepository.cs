using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(Context context) : base(context)
    {
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        return await _dbSet
            .Where(u => u.Role == role)
            .ToListAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(u => u.CuratedGroups)
            .Include(u => u.TaughtPerformances)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
