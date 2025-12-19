using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public interface IGroupRepository : IRepository<Group>
{
    Task<IEnumerable<Group>> GetBySpecialtyIdAsync(Guid specialtyId);
    Task<IEnumerable<Group>> GetByCourseAsync(int course);
    Task<Group?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Group>> GetAllWithDetailsAsync();
}
