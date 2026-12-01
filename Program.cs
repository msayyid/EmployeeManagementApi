using Microsoft.AspNetCore.Components.Infrastructure;
using Microsoft.EntityFrameworkCore; 
using Milestone10Practice4MixedPractice3.Data;
using Milestone10Practice4MixedPractice3.Models;
using Milestone10Practice4MixedPractice3.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// We use Scoped because EmployeeService depends on AppDbContext,
// which is also scoped by default.
//
// Each HTTP request gets its own service and database context,
// keeping its database operations and tracked changes separate.
builder.Services.AddScoped<EmployeeService>(); 
// singleton = One instance for the application's lifetime
// scoped = one instance per HTTP request
// transient = a new instance each time it is resolved
// i need a better/ simpler explanation on why we are using scoped

// here, before i look at any code: we need to register dbcontext with DI
// wher ewe also tell ef core to use sqlite
// after looking at the code: we also need to tell like the source fo the data base kidna thing
// which is in appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


// // register the services needed for controller-based APIs
// builder.Services.AddControllers(); // enabling controller support in our application


// the above AddControllers is replaced with the below code:

// prevent circular reference errors when converting
// related EF Core entities into JSON.
// Repeated references that would cause a cycle become null.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });
// this does not change anything in the database or the relationships.
// it only affects how our objects are converted into JSON responses

// register ProjectService with DI
// scoped means one service instance per HTTP request
builder.Services.AddScoped<ProjectService>(); // this tells the DI container:
// how to provide ProjectService when another class requests it
// to create one instance per HTTP request (when needed)


// Register SkillService with DI
// scoped means one instance per HTTP request
// we use Scoped because AppDbContext is also scoped
builder.Services.AddScoped<SkillService>(); 
// why scoped??? ------ Scoped means that each HTTP request gets its own instance of 
// SkillService when needed


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// map controller routes to HTTP endpoints
app.MapControllers();

app.Run();
// for the appsettings .josn i did look at the previous code, but i knew the idea, the db source goes in there



// section 2 - CRUD, Async Queries and Change Tracking