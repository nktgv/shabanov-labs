using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AcademicPerformancesController : ControllerBase
{
    private readonly IAcademicPerformanceRepository _repository;

    public AcademicPerformancesController(IAcademicPerformanceRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AcademicPerformance>>> GetAcademicPerformances()
    {
        var performances = await _repository.GetAllAsync();
        return Ok(performances);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AcademicPerformance>> GetAcademicPerformance(int id)
    {
        var performance = await _repository.GetByIdAsync(id);

        if (performance == null)
        {
            return NotFound();
        }

        return Ok(performance);
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<IEnumerable<AcademicPerformance>>> GetPerformancesByStudent(Guid studentId)
    {
        var performances = await _repository.GetByStudentIdAsync(studentId);
        return Ok(performances);
    }

    [HttpGet("subject/{subjectId}")]
    public async Task<ActionResult<IEnumerable<AcademicPerformance>>> GetPerformancesBySubject(Guid subjectId)
    {
        var performances = await _repository.GetBySubjectIdAsync(subjectId);
        return Ok(performances);
    }

    [HttpPost]
    public async Task<ActionResult<AcademicPerformance>> PostAcademicPerformance(AcademicPerformance performance)
    {
        var created = await _repository.AddAsync(performance);
        return CreatedAtAction(nameof(GetAcademicPerformance), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAcademicPerformance(int id, AcademicPerformance performance)
    {
        if (id != performance.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(performance);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAcademicPerformance(int id)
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
