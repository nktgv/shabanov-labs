using Microsoft.EntityFrameworkCore;
using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public class AcademicPerformanceRepository : IAcademicPerformanceRepository
{
    protected readonly Context _context;
    protected readonly DbSet<AcademicPerformance> _dbSet;

    public AcademicPerformanceRepository(Context context)
    {
        _context = context;
        _dbSet = context.Set<AcademicPerformance>();
    }

    public async Task<AcademicPerformance?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(ap => ap.Student)
            .Include(ap => ap.Subject)
            .Include(ap => ap.Teacher)
            .FirstOrDefaultAsync(ap => ap.Id == id);
    }

    public async Task<IEnumerable<AcademicPerformance>> GetAllAsync()
    {
        return await _dbSet
            .Include(ap => ap.Student)
            .Include(ap => ap.Subject)
            .Include(ap => ap.Teacher)
            .ToListAsync();
    }

    public async Task<IEnumerable<AcademicPerformance>> GetByStudentIdAsync(Guid studentId)
    {
        return await _dbSet
            .Where(ap => ap.StudentId == studentId)
            .Include(ap => ap.Subject)
            .Include(ap => ap.Teacher)
            .OrderBy(ap => ap.Semester)
            .ToListAsync();
    }

    public async Task<IEnumerable<AcademicPerformance>> GetBySubjectIdAsync(Guid subjectId)
    {
        return await _dbSet
            .Where(ap => ap.SubjectId == subjectId)
            .Include(ap => ap.Student)
            .Include(ap => ap.Teacher)
            .ToListAsync();
    }

    public async Task<AcademicPerformance> AddAsync(AcademicPerformance entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(AcademicPerformance entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        return entity != null;
    }
}
