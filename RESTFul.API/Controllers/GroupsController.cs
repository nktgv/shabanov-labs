using Microsoft.AspNetCore.Mvc;
using RESTFul.Domain.Entities;
using RESTFul.Infrastructure.Repositories;

namespace RESTFul.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupRepository _repository;

    public GroupsController(IGroupRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Group>>> GetGroups()
    {
        var groups = await _repository.GetAllWithDetailsAsync();
        return Ok(groups);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Group>> GetGroup(Guid id)
    {
        var group = await _repository.GetWithDetailsAsync(id);

        if (group == null)
        {
            return NotFound();
        }

        return Ok(group);
    }

    [HttpGet("specialty/{specialtyId}")]
    public async Task<ActionResult<IEnumerable<Group>>> GetGroupsBySpecialty(Guid specialtyId)
    {
        var groups = await _repository.GetBySpecialtyIdAsync(specialtyId);
        return Ok(groups);
    }

    [HttpGet("course/{course}")]
    public async Task<ActionResult<IEnumerable<Group>>> GetGroupsByCourse(int course)
    {
        var groups = await _repository.GetByCourseAsync(course);
        return Ok(groups);
    }

    [HttpPost]
    public async Task<ActionResult<Group>> PostGroup(Group group)
    {
        var created = await _repository.AddAsync(group);
        return CreatedAtAction(nameof(GetGroup), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutGroup(Guid id, Group group)
    {
        if (id != group.Id)
        {
            return BadRequest();
        }

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(group);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroup(Guid id)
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
