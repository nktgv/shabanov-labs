using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _repository;

    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        var students = await _repository.GetAllWithDetailsAsync();
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(Guid id)
    {
        var student = await _repository.GetWithDetailsAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpGet("group/{groupId}")]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudentsByGroup(Guid groupId)
    {
        var students = await _repository.GetByGroupIdAsync(groupId);
        return Ok(students);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudentsByStatus(StudentStatus status)
    {
        var students = await _repository.GetByStatusAsync(status);
        return Ok(students);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> PostStudent(Student student)
    {
        var created = await _repository.AddAsync(student);
        return CreatedAtAction(nameof(GetStudent), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutStudent(Guid id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(Guid id)
    {
        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
