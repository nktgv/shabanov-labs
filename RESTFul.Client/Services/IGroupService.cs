using RESTFul.Domain.Entities;

namespace RESTFul.Client.Services;

public interface IGroupService
{
    Task<List<Group>> GetAllAsync();
}
