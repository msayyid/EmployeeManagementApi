namespace Milestone10Practice4MixedPractice3.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    public string Department { get; set; } = ""; // non-nullable
    public decimal Salary { get; set; } // 0 by default
    public bool IsActive { get; set; } // false by default

    // Collection navigation property.
    // Allows us to access the employee's related projects when loaded.
    // We don't need another foreign key here because EmployeeId
    // inside Project already establishes the relationship.
    public List<Project> Projects { get; set; } = new();
    // navigate to many objects -> collection property
    
    
    // collection navigation property for the skills
    public List<Skill> Skills { get; set; } = new();
    
    

}