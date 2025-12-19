using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(Context context) : base(context)
    {
    }

    public async Task<IEnumerable<Group>> GetBySpecialtyIdAsync(Guid specialtyId)
    {
        return await _dbSet
            .Where(g => g.SpecialtyId == specialtyId)
            .Include(g => g.Specialty)
            .Include(g => g.Curator)
            .ToListAsync();
    }

    public async Task<IEnumerable<Group>> GetByCourseAsync(int course)
    {
        return await _dbSet
            .Where(g => g.Course == course)
            .Include(g => g.Specialty)
            .Include(g => g.Curator)
            .ToListAsync();
    }

    public async Task<Group?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(g => g.Specialty)
                .ThenInclude(s => s.Faculty)
            .Include(g => g.Curator)
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<IEnumerable<Group>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(g => g.Specialty)
            .Include(g => g.Curator)
            .ToListAsync();
    }
}
