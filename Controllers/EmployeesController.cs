using Microsoft.AspNetCore.Mvc;
using Milestone10Practice4MixedPractice3.Models;
using Milestone10Practice4MixedPractice3.Services;

namespace Milestone10Practice4MixedPractice3.Controllers;

[ApiController]
[Route("employees")]
public class EmployeesController : ControllerBase
{
    // declare a field to store the service reference
    private readonly EmployeeService _service; // 
    // private - accessible only from inside the class
    // readonly - cannot be reassigned after initialization or construction
    
    // receive the service instance from DI
    public EmployeesController(EmployeeService service)
    {
        _service = service;
        
    }
    
    // get all employees
    [HttpGet]
    public async Task<IActionResult>  GetAll()
    {
        var employees = await _service.GetAllAsync();

        return Ok(employees);
    }
    
    // get employee by id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }
    
    // create an employee
    [HttpPost]
    public async Task<IActionResult> Create(Employee employee)
    {
        if (string.IsNullOrWhiteSpace(employee.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(employee.Department))
        {
            return BadRequest("Department cannot be empty");
        }
        
        var createdEmployee = await _service.CreateAsync(employee);
        return CreatedAtAction(
            nameof(GetById), // method used to retrieve the employee
            new { id = createdEmployee.Id }, // route parameter needed by that method | what values are needed to retrieve it
            createdEmployee); // response body
    }
    
    // update an employee
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Employee updatedEmployee)
    {
        if (string.IsNullOrWhiteSpace(updatedEmployee.Name))
        {
            return BadRequest("Name cannot be empty");
            
        }

        if (string.IsNullOrWhiteSpace(updatedEmployee.Department))
        {
            return BadRequest("Department cannot be empty");
        }
        
        var employee = await _service.UpdateAsync(id, updatedEmployee);
        
        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }
    
    // Delete an employee
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool result = await _service.DeleteAsync(id);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
    
    // get active employees
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var activeEmployees = await _service.GetActiveAsync();
        return Ok(activeEmployees);
    }
    
    
    // get an employee with their projects
    [HttpGet("{id}/with-projects")]
    public async Task<IActionResult> GetByIdWithProjects(int id)
    {
        var employee = await _service.GetByIdWithProjectsAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
        // now we need to handle the JSON circular references
        // EF Core connects teh related objects in both directions. When ASP.NET tries
        // to convert these objects into JSON (serialization), it encounters a circular
        // reference and throws and exception.
        // ReferenceHandler.IgnoreCycles handles this -> some changes are made in the Program.cs
    }
    
    
    // assign a skill to an employee
    [HttpPost("{employeeId}/skills/{skillId}")] // we are creating a new relationship between two existing entities
    // this inserts a new row into the EmployeeSkill junction table
    public async Task<IActionResult> AddSkill(int employeeId, int skillId)
    {
        var result = await _service.AddSkillToEmployeeAsync(employeeId, skillId);
        if (!result)
        {
            return NotFound();
        }

        return NoContent(); // the operation succeeded, there is no response body to return
    }
    
    
    // Get an employee with their skill
    [HttpGet("{id}/with-skills")]
    public async Task<IActionResult> GetByIdWithSkills(int id)
    {
        var employee = await _service.GetByIdWithSkillsAsync(id);
        if (employee is null)
        {
            return NotFound();
        }
        
        return Ok(employee);
    }
    
}