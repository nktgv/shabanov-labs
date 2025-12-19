using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public interface IStudentRepository : IRepository<Student>
{
    Task<IEnumerable<Student>> GetByGroupIdAsync(Guid groupId);
    Task<IEnumerable<Student>> GetByStatusAsync(StudentStatus status);
    Task<Student?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Student>> GetAllWithDetailsAsync();
}
