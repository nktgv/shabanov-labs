using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public interface IAcademicPerformanceRepository
{
    Task<AcademicPerformance?> GetByIdAsync(int id);
    Task<IEnumerable<AcademicPerformance>> GetAllAsync();
    Task<IEnumerable<AcademicPerformance>> GetByStudentIdAsync(Guid studentId);
    Task<IEnumerable<AcademicPerformance>> GetBySubjectIdAsync(Guid subjectId);
    Task<AcademicPerformance> AddAsync(AcademicPerformance entity);
    Task UpdateAsync(AcademicPerformance entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
