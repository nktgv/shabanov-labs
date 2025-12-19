using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetWithDetailsAsync(Guid id);
}
