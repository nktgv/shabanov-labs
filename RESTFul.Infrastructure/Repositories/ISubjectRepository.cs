using RESTFul.Domain.Entities;

namespace RESTFul.Infrastructure.Repositories;

public interface ISubjectRepository : IRepository<Subject>
{
    Task<Subject?> GetWithDetailsAsync(Guid id);
}
