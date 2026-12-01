using Microsoft.EntityFrameworkCore;
using Milestone10Practice4MixedPractice3.Data;

namespace Milestone10Practice4MixedPractice3.Services;
using Milestone10Practice4MixedPractice3.Models;

public class SkillService
{
    private readonly AppDbContext _context;

    public SkillService(AppDbContext context)
    {
        _context = context;
    }
    
    // create a skill
    public async Task<Skill> CreateAsync(Skill skill)
    {
        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();
        return skill;
    }
    
    
    // retrieve a skill with its employees
    public async Task<Skill?> GetByIdWithEmployeesAsync(int id)
    {
        var skill = await _context.Skills
            .Include(s => s.Employees)
            .FirstOrDefaultAsync(s => s.Id == id);

        return skill;
    }
}