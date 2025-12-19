using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpecialtiesController : ControllerBase
{
    private readonly ISpecialtyRepository _repository;

    public SpecialtiesController(ISpecialtyRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Specialty>>> GetSpecialties()
    {
        var specialties = await _repository.GetAllWithDetailsAsync();
        return Ok(specialties);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Specialty>> GetSpecialty(Guid id)
    {
        var specialty = await _repository.GetWithDetailsAsync(id);

        if (specialty == null)
        {
            return NotFound();
        }

        return Ok(specialty);
    }

    [HttpGet("faculty/{facultyId}")]
    public async Task<ActionResult<IEnumerable<Specialty>>> GetSpecialtiesByFaculty(Guid facultyId)
    {
        var specialties = await _repository.GetByFacultyIdAsync(facultyId);
        return Ok(specialties);
    }

    [HttpPost]
    public async Task<ActionResult<Specialty>> PostSpecialty(Specialty specialty)
    {
        var created = await _repository.AddAsync(specialty);
        return CreatedAtAction(nameof(GetSpecialty), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutSpecialty(Guid id, Specialty specialty)
    {
        if (id != specialty.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(specialty);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSpecialty(Guid id)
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
