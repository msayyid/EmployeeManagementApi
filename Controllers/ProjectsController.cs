using Microsoft.AspNetCore.Mvc;
using Milestone10Practice4MixedPractice3.Services;

namespace Milestone10Practice4MixedPractice3.Controllers;
using Milestone10Practice4MixedPractice3.Models;

[ApiController]
[Route("projects")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectService _service; // declaring a service field

    public ProjectsController(ProjectService service)
    {
        _service = service; 
        // receive the service from DI 
    }
    
    
    // create a project
    [HttpPost]
    public async Task<IActionResult> Create(Project newProject)
    {
        if (string.IsNullOrWhiteSpace(newProject.Name))
        {
            return BadRequest("Name cannot be empty");
        }
    
        // create the project through the service
        var result = await _service.CreateAsync(newProject);
        
        // the service returns null if the employee doesn't exist
        if (result is null)
        {
            return BadRequest("Employee doesn't exist");
        }

        return Ok(result);
        
        // Controller -> validates input and returns HTTP response
        // Service -> checks whether the employee exists; -> creates and saves the project
    }
    
    
    // get a project with its employee
    [HttpGet("{id}/with-employee")]
    public async Task<IActionResult> GetByIdWithEmployee(int id)
    {
        
        // remember! controller doesn't need Include() because the service already loads
        // the related employee
        var result = await _service.GetByIdWithEmployeeAsync(id); 
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
    
    
    
    // // Get all
    // [HttpGet]
    // public async Task<IActionResult> GetAll()
    // {
    //     
    // }
}