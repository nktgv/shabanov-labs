using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public interface IFacultyRepository : IRepository<Faculty>
{
    Task<Faculty?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Faculty>> GetAllWithDetailsAsync();
}
