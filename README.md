# Employee Management API

A RESTful backend API for managing employees, projects and professional
skills, built with C#, ASP.NET Core, Entity Framework Core and SQLite.

## Features

- Full CRUD operations for employees
- Filtering employees by active status
- Project creation and employee assignment
- Skill creation and assignment to employees
- One-to-many and many-to-many relationships
- Duplicate skill assignment prevention
- Asynchronous database operations
- Input validation and appropriate HTTP status codes
- Persistent storage using SQLite
- Database schema management through EF Core migrations

## Technologies

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application platform |
| ASP.NET Core | REST API framework |
| Entity Framework Core | Object-relational mapping |
| SQLite | Relational database |
| LINQ | Data querying |
| Dependency Injection | Dependency and lifetime management |

## Application Architecture

The application separates HTTP request handling,
business logic and database access.

```text
HTTP Request
     |
     v
Controllers
     |
     v
Services
     |
     v
AppDbContext
     |
     v
Entity Framework Core
     |
     v
SQLite Database
```

### Project Structure

```text
EmployeeManagementApi/
├── Controllers/
│   ├── EmployeesController.cs
│   ├── ProjectsController.cs
│   └── SkillsController.cs
├── Services/
│   ├── EmployeeService.cs
│   ├── ProjectService.cs
│   └── SkillService.cs
├── Models/
│   ├── Employee.cs
│   ├── Project.cs
│   └── Skill.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
├── Program.cs
├── appsettings.json
├── requests.http
└── EmployeeManagementApi.csproj
```

## Database Design

### Entities

| Employee | Project | Skill |
|---|---|---|
| Id | Id | Id |
| Name | Name | Name |
| Department | IsCompleted | |
| Salary | EmployeeId (FK) | |
| IsActive | | |

### Relationships

- **Employee to Project (one-to-many):** An employee can manage
  multiple projects. Each project belongs to one employee.
- **Employee to Skill (many-to-many):** An employee can have
  multiple skills, and a skill can belong to multiple employees.

EF Core automatically manages the EmployeeSkill junction table,
which contains two foreign keys forming a composite primary key.

```mermaid
erDiagram
    EMPLOYEE ||--o{ PROJECT : manages
    EMPLOYEE ||--o{ EMPLOYEE_SKILL : has
    SKILL ||--o{ EMPLOYEE_SKILL : assigned_to

    EMPLOYEE {
        int Id PK
        string Name
        string Department
        decimal Salary
        bool IsActive
    }

    PROJECT {
        int Id PK
        string Name
        bool IsCompleted
        int EmployeeId FK
    }

    SKILL {
        int Id PK
        string Name
    }

    EMPLOYEE_SKILL {
        int EmployeesId PK,FK
        int SkillsId PK,FK
    }
```

## API Endpoints

### Employees

| Method | Endpoint | Description |
|---|---|---|
| GET | /employees | Retrieve all employees |
| GET | /employees/{id} | Retrieve an employee |
| GET | /employees/active | Retrieve active employees |
| POST | /employees | Create an employee |
| PUT | /employees/{id} | Update an employee |
| DELETE | /employees/{id} | Delete an employee |
| GET | /employees/{id}/with-projects | Retrieve employee with projects |
| GET | /employees/{id}/with-skills | Retrieve employee with skills |
| POST | /employees/{employeeId}/skills/{skillId} | Assign a skill |

### Projects

| Method | Endpoint | Description |
|---|---|---|
| POST | /projects | Create a project for an existing employee |
| GET | /projects/{id}/with-employee | Retrieve project with employee |

### Skills

| Method | Endpoint | Description |
|---|---|---|
| POST | /skills | Create a skill |
| GET | /skills/{id}/with-employees | Retrieve skill with employees |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Entity Framework Core CLI tools

### Installation

Clone the repository:

```bash
git clone https://github.com/msayyid/EmployeeManagementApi.git
cd EmployeeManagementApi
```

Restore dependencies:

```bash
dotnet restore
```

Install the EF Core CLI tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Create the SQLite database using the existing migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

Use the URL displayed in the terminal to access the API.

## Example Request

Create an employee:

```http
POST /employees
Content-Type: application/json

{
  "name": "Alice",
  "department": "Engineering",
  "salary": 45000,
  "isActive": true
}
```

Example response:

```json
{
  "id": 1,
  "name": "Alice",
  "department": "Engineering",
  "salary": 45000,
  "isActive": true,
  "projects": [],
  "skills": []
}
```

## Testing

The repository includes a requests.http file containing HTTP
requests for manually testing API endpoints, CRUD operations,
relationships and invalid requests.

Update the request URLs if the application uses a different port.
Use the IDs returned by the API when testing related resources.

## Current Scope and Future Improvements

This project focuses on the fundamentals of database-backed
backend development.

Potential improvements include:

- Request and response DTOs
- Centralized validation and exception handling
- Authentication and authorization
- Pagination, sorting and advanced filtering
- Automated integration tests
- Docker containerization
- Cloud deployment

## Learning Objectives

This project was developed as hands-on practice in:

- REST API development
- Layered application architecture
- Dependency injection and scoped services
- Asynchronous programming
- Relational database design
- EF Core migrations and change tracking
- Navigation properties and eager loading
- Foreign keys and junction tables
