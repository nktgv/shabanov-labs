using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentRepository _repository;

    public EnrollmentsController(IEnrollmentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollments()
    {
        var enrollments = await _repository.GetAllWithDetailsAsync();
        return Ok(enrollments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Enrollment>> GetEnrollment(Guid id)
    {
        var enrollment = await _repository.GetByIdAsync(id);

        if (enrollment == null)
        {
            return NotFound();
        }

        return Ok(enrollment);
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollmentsByStudent(Guid studentId)
    {
        var enrollments = await _repository.GetByStudentIdAsync(studentId);
        return Ok(enrollments);
    }

    [HttpGet("type/{type}")]
    public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollmentsByType(EnrollmentType type)
    {
        var enrollments = await _repository.GetByTypeAsync(type);
        return Ok(enrollments);
    }

    [HttpPost]
    public async Task<ActionResult<Enrollment>> PostEnrollment(Enrollment enrollment)
    {
        var created = await _repository.AddAsync(enrollment);
        return CreatedAtAction(nameof(GetEnrollment), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutEnrollment(Guid id, Enrollment enrollment)
    {
        if (id != enrollment.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(enrollment);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEnrollment(Guid id)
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
