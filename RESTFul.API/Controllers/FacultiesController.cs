using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacultiesController : ControllerBase
{
    private readonly IFacultyRepository _repository;

    public FacultiesController(IFacultyRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Faculty>>> GetFaculties()
    {
        var faculties = await _repository.GetAllWithDetailsAsync();
        return Ok(faculties);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Faculty>> GetFaculty(Guid id)
    {
        var faculty = await _repository.GetWithDetailsAsync(id);

        if (faculty == null)
        {
            return NotFound();
        }

        return Ok(faculty);
    }

    [HttpPost]
    public async Task<ActionResult<Faculty>> PostFaculty(Faculty faculty)
    {
        var created = await _repository.AddAsync(faculty);
        return CreatedAtAction(nameof(GetFaculty), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutFaculty(Guid id, Faculty faculty)
    {
        if (id != faculty.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(faculty);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFaculty(Guid id)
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
