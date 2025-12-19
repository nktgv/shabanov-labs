using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectRepository _repository;

    public SubjectsController(ISubjectRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subject>>> GetSubjects()
    {
        var subjects = await _repository.GetAllAsync();
        return Ok(subjects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Subject>> GetSubject(Guid id)
    {
        var subject = await _repository.GetWithDetailsAsync(id);

        if (subject == null)
        {
            return NotFound();
        }

        return Ok(subject);
    }

    [HttpPost]
    public async Task<ActionResult<Subject>> PostSubject(Subject subject)
    {
        var created = await _repository.AddAsync(subject);
        return CreatedAtAction(nameof(GetSubject), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutSubject(Guid id, Subject subject)
    {
        if (id != subject.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(subject);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSubject(Guid id)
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
