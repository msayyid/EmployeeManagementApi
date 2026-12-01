using Milestone10Practice4MixedPractice3.Models;

namespace Milestone10Practice4MixedPractice3.Data;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext // inherit ef core functionality
{
    // haven't looked at the code yet, here's what we need to do
    // we ahve to receive configration from the DI, with the configuraiotn 
    public AppDbContext(DbContextOptions<AppDbContext> options)  // receive configuration
        : base(options) // pass configuration to the parent
    {
        // i had to look for the syntax
    }
    
    // this was done before looking at the code
    public DbSet<Employee> Employees { get; set; } = null!; // i added null! after looking at the previous code
    
    // ef core access point for querying, adding
    // and removing projects from the database
    public DbSet<Project> Projects { get; set; } = null!; // this means we get to have access to the actual db - yes that is correct

    public DbSet<Skill> Skills { get; set; } = null!;
    // after adding new table, we need to create migrations and apply them,
    // so that the changes are made in the actual database

}