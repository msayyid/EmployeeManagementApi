namespace Milestone10Practice4MixedPractice3.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    public bool IsCompleted { get; set; }
    public int EmployeeId { get; set; } // foreign-key
    
    // navigation property: provides access to the related Employee object
    public Employee? Employee { get; set; } 
}