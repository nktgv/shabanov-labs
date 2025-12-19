using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public class FacultyRepository : Repository<Faculty>, IFacultyRepository
{
    public FacultyRepository(Context context) : base(context)
    {
    }

    public async Task<Faculty?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(f => f.Dean)
            .Include(f => f.Specialties)
            .Include(f => f.Staff)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<IEnumerable<Faculty>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(f => f.Dean)
            .Include(f => f.Specialties)
            .ToListAsync();
    }
}
