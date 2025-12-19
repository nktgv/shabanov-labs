using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentId);
    Task<IEnumerable<Enrollment>> GetByTypeAsync(EnrollmentType type);
    Task<IEnumerable<Enrollment>> GetAllWithDetailsAsync();
}
