using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public interface ISpecialtyRepository : IRepository<Specialty>
{
    Task<IEnumerable<Specialty>> GetByFacultyIdAsync(Guid facultyId);
    Task<Specialty?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Specialty>> GetAllWithDetailsAsync();
}
