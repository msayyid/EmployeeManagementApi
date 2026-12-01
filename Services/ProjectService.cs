using Microsoft.EntityFrameworkCore;
using Milestone10Practice4MixedPractice3.Data;

namespace Milestone10Practice4MixedPractice3.Services;
using Milestone10Practice4MixedPractice3.Models;

public class ProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    } // basically we declared a Appdbcontext field, then the contsructor actually brings the configured Appdbcontext and assigns it to ours
    // this way we get to have access to the database, i need confirmation in here --- all good and correct
    
    // create a project;
    // a project must belong to an existing employee
    public async Task<Project?> CreateAsync(Project project)
    {
        // check if the employeeId exists
        // var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == project.EmployeeId);
        bool employeeExists = await _context.Employees.AnyAsync(e => e.Id == project.EmployeeId);
        if (!employeeExists)
        {
            return null;
        }

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;

    }
    
    
    // retrieve a project with its employee
    public async Task<Project?> GetByIdWithEmployeeAsync(int id)
    {
        var project = await _context.Projects
            .Include(p =>p.Employee) // i couldn't remember this one
            .FirstOrDefaultAsync(p => p.Id == id);
        // Include() expects us to specify which navigation property we want to load

        if (project is null)
        {
            return null;
        }

        return project;
    }
    
    
    
}