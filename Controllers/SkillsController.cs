using Microsoft.AspNetCore.Mvc;
using Milestone10Practice4MixedPractice3.Models;
using Milestone10Practice4MixedPractice3.Services;

namespace Milestone10Practice4MixedPractice3.Controllers;

[ApiController]
[Route("skills")]
public class SkillsController : ControllerBase
{
    private readonly SkillService _service;

    public SkillsController(SkillService service)
    {
        _service = service;
    }

    
    // create a skill endpoint
    [HttpPost]
    public async Task<IActionResult> Create(Skill skill)
    {
        if (string.IsNullOrWhiteSpace(skill.Name))
        {
            return BadRequest("Skill name cannot be empty");

        }

        var createdSkill = await _service.CreateAsync(skill);
        return Ok(createdSkill);
    }
    
    
    // get a skill with its employee
    [HttpGet("{id}/with-employees")]
    public async Task<IActionResult> GetByIdWithEmployees(int id)
    {
        var skill = await _service.GetByIdWithEmployeesAsync(id);
        if (skill is null)
        {
            return NotFound();
        }

        return Ok(skill);

    }
}