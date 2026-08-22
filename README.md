# Employee Management .NET

Employee management system built with ASP.NET Core MVC, Clean Architecture principles, Entity Framework Core and SQL Server.

## Overview

Employee Management .NET is a web application designed to centralize and manage employee information through a structured business workflow.

The system provides functionality for creating, consulting, updating and deleting employee records, while applying business validations to maintain data consistency and prevent duplicated information.

The application separates presentation, application logic, domain entities and infrastructure concerns, providing a maintainable structure for evolving the system as new business requirements are introduced.

## Key Features

* Employee registration
* Employee listing
* Employee search and filtering
* Employee information update
* Employee deletion with confirmation
* Business rule validation
* Automatic email generation
* Unique email handling
* Pagination
* Exception handling
* SQL Server persistence
* Entity Framework Core migrations
* Unit testing for application services
* Layered application architecture

## Application Workflow

The application follows a simple employee management workflow:

```text
                 ┌──────────────────┐
                 │  Employee Data   │
                 └────────┬─────────┘
                          │
                          ▼
                ┌─────────────────────┐
                │ Business Validation │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │     Persistence     │
                │     SQL Server      │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │ Employee Management │
                │  Search / Update /  │
                │  Delete / Create    │
                └─────────────────────┘
```

Business rules are handled within the application layer rather than directly inside the presentation layer.

## Architecture

The project follows a layered architecture inspired by Clean Architecture principles.

The main objective is to keep business logic independent from the presentation and persistence concerns.

```text
┌────────────────────────────────────────┐
│              Web / MVC                 │
│                                        │
│ Controllers · Views · ViewModels       │
└──────────────────────┬─────────────────┘
                       │
                       ▼
┌────────────────────────────────────────┐
│             Application                │
│                                        │
│ DTOs · Services · Interfaces           │
│ Helpers · Exceptions                   │
└──────────────────────┬─────────────────┘
                       │
                       ▼
┌────────────────────────────────────────┐
│                Domain                  │
│                                        │
│ Entities · Enums · Business Concepts   │
└──────────────────────┬─────────────────┘
                       │
                       ▼
┌────────────────────────────────────────┐
│             Infrastructure             │
│                                        │
│ Repositories · DbContext · Migrations  │
│ SQL Server / Entity Framework Core     │
└────────────────────────────────────────┘
```

### Domain

Contains the core entities and domain concepts used by the application.

This layer represents the business model without depending on the web interface or database implementation.

### Application

Contains the application's use-case logic and business orchestration.

Responsibilities include:

* Application services
* DTOs
* Interfaces
* Business validations
* Exception handling
* Application helpers

### Infrastructure

Contains the persistence implementation and infrastructure-specific components.

Responsibilities include:

* Entity Framework Core
* SQL Server integration
* Database context
* Repository implementations
* Database migrations

### Web

Contains the ASP.NET Core MVC presentation layer.

Responsibilities include:

* Controllers
* Views
* View models
* User interaction
* Request and response handling

## Business Rules

The application applies business rules during employee operations to maintain data integrity.

Examples include:

* Preventing duplicated identification records.
* Generating employee email addresses automatically.
* Ensuring generated email addresses remain unique.
* Validating employee information before persistence.
* Applying business validations when employee information is updated.
* Handling invalid operations through application-level exceptions.

These rules are implemented within the application layer instead of being coupled to the MVC views.

## Employee Management

The system provides the main operations required to manage employee information.

### Create

Users can register new employees through the web interface.

The application validates the submitted information before storing the employee in the database.

### Read

Employees can be displayed through a paginated listing.

The system also supports filtering to facilitate employee searches.

### Update

Existing employee information can be modified while maintaining the application's business rules.

When relevant employee information changes, the email generation logic can be reapplied to maintain consistency.

### Delete

Employees can be removed through the web interface with confirmation before the operation is completed.

## Email Generation

The application includes automatic employee email generation.

When an employee is registered, the system generates an email address based on the employee's information.

The application also handles scenarios where the generated address already exists, ensuring that each employee receives a unique email address.

This logic is implemented as part of the application business rules rather than being handled directly by the presentation layer.

## Pagination and Filtering

The employee listing supports pagination to avoid loading the complete dataset into a single view.

The application also provides filtering capabilities based on employee information, allowing users to locate records more efficiently.

## Error Handling

Application-level exceptions are used to handle invalid operations and business rule violations.

This keeps error handling separated from the presentation concerns and allows controllers to focus primarily on request handling and view interaction.

## Testing

The repository includes unit tests focused on application services and business rules.

The tests cover scenarios such as:

* Preventing duplicated identification records.
* Generating unique employee email addresses.
* Successfully creating an employee when all validations are satisfied.

Testing is isolated from external infrastructure by using mocked dependencies.

### Testing Stack

* xUnit
* Moq
* FluentAssertions
* Native xUnit assertions

Run the test suite with:

```bash
dotnet test
```

## Technology Stack

| Category             | Technology                                           |
| -------------------- | ---------------------------------------------------- |
| Language             | C# 12                                                |
| Framework            | ASP.NET Core MVC                                     |
| Runtime              | .NET 8                                               |
| ORM                  | Entity Framework Core                                |
| Database             | SQL Server                                           |
| UI                   | Razor Views, HTML, CSS, Bootstrap                    |
| Architecture         | Layered Architecture / Clean Architecture principles |
| Data Access          | Repository Pattern                                   |
| Testing              | xUnit, Moq, FluentAssertions                         |
| Dependency Injection | ASP.NET Core built-in DI                             |

## Project Structure

```text
employee-management-dotnet/
│
├── Cidenet.Application/
│   ├── DTOs/
│   ├── Excepciones/
│   ├── Helpers/
│   ├── Interfaces/
│   └── Servicios/
│
├── Cidenet.Domain/
│   ├── Entidades/
│   └── Enums/
│
├── Cidenet.Infraestructure/
│   ├── Migrations/
│   ├── Persistencia/
│   └── Repositorios/
│
├── PruebaCidenet.Web/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   └── Program.cs
│
├── Cidenet.Application.Tests/
│
├── .gitignore
└── README.md
```

> The project structure reflects the current repository organization. Some project and folder names retain their original naming conventions.

## Database

The application uses SQL Server as its persistence layer and Entity Framework Core for object-relational mapping and database migrations.

The database stores employee information and supports the persistence operations required by the application.

Entity Framework Core migrations are included in the Infrastructure layer.

## Getting Started

### Prerequisites

Before running the application, make sure you have:

* .NET 8 SDK or later
* SQL Server
* Visual Studio 2022 or VS Code
* Git

### Clone the Repository

```bash
git clone https://github.com/Estivenp-dev/employee-management-dotnet.git
cd employee-management-dotnet
```

### Configure the Database

Configure the SQL Server connection string in the web application's configuration.

For example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=EmployeeManagement;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Adjust the connection string according to your local SQL Server configuration.

### Restore Dependencies

```bash
dotnet restore
```

### Apply Database Migrations

Run:

```bash
dotnet ef database update
```

If the Entity Framework Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### Run the Application

```bash
dotnet run
```

Alternatively, open the solution in Visual Studio and run the web project.

### Run Tests

```bash
dotnet test
```

## Design Principles

The project applies several software engineering principles:

* Separation of concerns
* Dependency inversion
* Single responsibility
* Application-level business rules
* Repository abstraction
* Service-based application logic
* Dependency injection
* Domain isolation
* Presentation and persistence separation
* Automated unit testing

## What This Project Demonstrates

This project demonstrates practical experience building a structured .NET web application with:

* C#
* .NET 8
* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* Clean Architecture principles
* Layered architecture
* Repository Pattern
* Application Services
* DTOs
* Dependency Injection
* Business rule validation
* Exception handling
* Unit testing
* Pagination and filtering
* Database migrations

## Project Status

This project is maintained as a portfolio application demonstrating the design and implementation of an employee management system using the .NET ecosystem.

The repository focuses on application architecture, business logic, persistence and maintainable software development practices.

## Author

**Estiven Parra**

Full Stack Developer | Backend | AI-Assisted Software Engineering

* LinkedIn: https://www.linkedin.com/in/estivenparradev/
* GitHub: https://github.com/Estivenp-dev
