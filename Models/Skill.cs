namespace Milestone10Practice4MixedPractice3.Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    
    // collection navigation property
    // provides access to employees who have this skill
    public List<Employee> Employees { get; set; } = new(); // new() initializes an empty list instead of leaving it as null;

    // since it is a many-to-many relationship
    // we do not need to include FK inside the tables
    // we will have a junction table
    
    // in a many-to-many relationship, the FKs are stored in a junction table
    // EF Core can automatically create this junction table
    // when both entities have collection navigation properties
}