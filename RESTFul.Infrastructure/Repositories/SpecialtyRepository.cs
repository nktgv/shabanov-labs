using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public class SpecialtyRepository : Repository<Specialty>, ISpecialtyRepository
{
    public SpecialtyRepository(Context context) : base(context)
    {
    }

    public async Task<IEnumerable<Specialty>> GetByFacultyIdAsync(Guid facultyId)
    {
        return await _dbSet
            .Where(s => s.FacultyId == facultyId)
            .Include(s => s.Faculty)
            .ToListAsync();
    }

    public async Task<Specialty?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.Faculty)
            .Include(s => s.Groups)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Specialty>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(s => s.Faculty)
            .ToListAsync();
    }
}
