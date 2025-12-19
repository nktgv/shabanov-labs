using System.Net.Http.Json;
using RESTFul.Domain.Entities;

namespace RESTFul.Client.Services;

public class StudentService : IStudentService
{
    private readonly HttpClient _httpClient;

    public StudentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        // Получаем список студентов
        var result = await _httpClient.GetFromJsonAsync<List<Student>>("api/students");
        return result ?? new List<Student>();
    }

    public async Task CreateAsync(Student student)
    {
        // Создаем DTO (Data Transfer Object) - анонимный объект.
        // Перечисляем ВСЕ поля, которые есть в модели Student, кроме навигационных (Group, Enrollments).
        // Это гарантирует, что на сервер уедет чистый JSON без циклов.
        var studentDto = new
        {
            // Id = student.Id, // Обычно ID генерит БД, но если Guid создается на клиенте, раскомментируйте
            
            FirstName = student.FirstName,
            LastName = student.LastName,
            MiddleName = student.MiddleName,
            
            BirthDate = student.BirthDate,
            
            Email = student.Email,
            Phone = student.Phone,
            
            PassportSeries = student.PassportSeries,
            PassportNumber = student.PassportNumber,
            
            EnrollmentDate = student.EnrollmentDate,
            Status = student.Status,
            
            GroupId = student.GroupId
        };

        var response = await _httpClient.PostAsJsonAsync("api/students", studentDto);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new Exception($"Сервер вернул ошибку {response.StatusCode}: {errorBody}");
        }
    }
}
