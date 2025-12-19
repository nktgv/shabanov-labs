using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(Context context) : base(context)
    {
    }

    public async Task<IEnumerable<Student>> GetByGroupIdAsync(Guid groupId)
    {
        return await _dbSet
            .Where(s => s.GroupId == groupId)
            .Include(s => s.Group)
            .ToListAsync();
    }

    public async Task<IEnumerable<Student>> GetByStatusAsync(StudentStatus status)
    {
        return await _dbSet
            .Where(s => s.Status == status)
            .Include(s => s.Group)
            .ToListAsync();
    }

    public async Task<Student?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.Group)
                .ThenInclude(g => g.Specialty)
            .Include(s => s.Enrollments)
            .Include(s => s.AcademicRecords)
                .ThenInclude(ar => ar.Subject)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Student>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(s => s.Group)
                .ThenInclude(g => g.Specialty)
            .ToListAsync();
    }
}
