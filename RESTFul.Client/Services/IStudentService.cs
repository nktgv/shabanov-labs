using RESTFul.Domain.Entities;

namespace RESTFul.Client.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task CreateAsync(Student student);
    // Тут можно добавить Delete, Update
}
