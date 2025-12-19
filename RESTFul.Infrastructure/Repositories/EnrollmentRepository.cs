using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public class EnrollmentRepository : Repository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(Context context) : base(context)
    {
    }

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentId)
    {
        return await _dbSet
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Student)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Enrollment>> GetByTypeAsync(EnrollmentType type)
    {
        return await _dbSet
            .Where(e => e.Type == type)
            .Include(e => e.Student)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Enrollment>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(e => e.Student)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }
}
