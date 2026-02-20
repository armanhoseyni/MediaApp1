# MediaApp

MediaApp is a scalable and maintainable ASP.NET Core Web API built using **Clean Architecture**, **CQRS pattern**, and modern .NET technologies.

The project demonstrates enterprise-level architecture practices including separation of concerns, dependency inversion, and modular feature organization.

---

# 📌 Table of Contents

- Overview
- Architecture
- Technologies Used
- Project Structure
- Layer Responsibilities
- Request Flow
- Database Configuration
- How to Run the Project
- Migrations
- Validation Pipeline
- Mapping Strategy
- Dependency Injection
- Error Handling
- Testing Strategy
- Future Improvements

---

# 📖 Overview

MediaApp is designed using **Clean Architecture principles** to ensure:

- High maintainability
- Scalability
- Testability
- Clear separation of responsibilities
- Independent business logic layer

The project follows:

- Clean Architecture
- CQRS (Command Query Responsibility Segregation)
- Mediator Pattern
- SOLID Principles
- Repository Abstraction

---

# 🏗 Architecture

The system follows Clean Architecture layering:

```
API → Application → Domain
          ↓
    Infrastructure
```

### Dependency Rules

- Domain has no dependencies.
- Application depends only on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.

---

# 🛠 Technologies Used

## 1. ASP.NET Core Web API

- RESTful API development
- Middleware pipeline
- Built-in dependency injection
- Swagger integration

---

## 2. Entity Framework Core

- ORM for database interaction
- DbContext & DbSet
- Fluent API configurations
- LINQ queries
- Database migrations

---

## 3. MediatR (CQRS Implementation)

Used to implement the Mediator pattern and CQRS.

Instead of calling services directly from controllers:

```
Controller → MediatR → Handler → Repository → DbContext
```

### Why MediatR?

- Decouples controllers from business logic
- Modular feature organization
- Easier unit testing
- Supports pipeline behaviors

---

## 4. CQRS Pattern

Separates read and write operations.

- Commands → Write operations
- Queries → Read operations

Each feature contains:

```
Feature
 ├── Command
 ├── Query
 ├── Handler
 ├── Validator
 └── DTO
```

---

## 5. AutoMapper

Used to map between:

- Entity ↔ DTO
- Request Model ↔ Domain Model

Benefits:

- Removes manual mapping code
- Cleaner handlers
- Centralized mapping profiles

---

## 6. FluentValidation

Used to validate incoming commands and queries.

- Each command/query has its own validator
- Integrated with MediatR pipeline
- Validation occurs before handler execution

Benefits:

- Clean validation logic
- Separation of concerns
- Reusable validation rules

---

## 7. SQL Server

- Relational database
- Used with EF Core
- Supports migrations and schema management

---

## 8. Swagger (Swashbuckle)

Interactive API documentation available at:

```
https://localhost:{port}/swagger
```

---

# 📂 Project Structure

```
MediaApp
│
├── MediaApp.API
│   ├── Controllers
│   ├── Middleware
│   ├── Extensions
│   ├── Program.cs
│   └── appsettings.json
│
├── MediaApp.Application
│   ├── Features
│   │   ├── Media
│   │   │   ├── Commands
│   │   │   ├── Queries
│   │   │   ├── Handlers
│   │   │   └── Validators
│   ├── DTOs
│   ├── Interfaces
│   ├── Behaviors
│   └── MappingProfiles
│
├── MediaApp.Domain
│   ├── Entities
│   ├── Enums
│   └── ValueObjects
│
├── MediaApp.Infrastructure
│   ├── Persistence
│   │   ├── ApplicationDbContext
│   │   ├── Configurations
│   │   └── Migrations
│   ├── Repositories
│   └── Services
│
└── MediaApp.sln
```

---

# 🔎 Layer Responsibilities

## Domain Layer

Contains:

- Core entities
- Business rules
- Enums
- Value objects

No external dependencies.

---

## Application Layer

Contains:

- Commands
- Queries
- Handlers
- DTOs
- Validators
- Interfaces
- Mapping profiles
- Pipeline behaviors

Depends only on Domain.

No EF Core references here.

---

## Infrastructure Layer

Contains:

- EF Core DbContext
- Database configurations
- Repository implementations
- External services

Implements interfaces defined in Application layer.

---

## API Layer

Contains:

- Controllers
- Middleware
- Dependency injection configuration
- Swagger setup
- Global exception handling

Entry point of the application.

---

# 🔁 Request Flow Example

### Create Media Example

1. HTTP POST request hits Controller
2. Controller sends `CreateMediaCommand` via MediatR
3. FluentValidation validates the command
4. Handler executes business logic
5. Repository saves data using EF Core
6. AutoMapper maps Entity → DTO
7. Response returned to client

---

# 🗄 Database Configuration

Connection string is located in:

```
MediaApp.API/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=MediaAppDb;Trusted_Connection=True;"
}
```

---

# ▶️ How to Run the Project

## 1️⃣ Clone the Repository

```bash
git clone <repository-url>
cd MediaApp
```

---

## 2️⃣ Configure Database

Update connection string in:

```
MediaApp.API/appsettings.json
```

---

## 3️⃣ Apply Migrations

If migrations already exist:

```bash
dotnet ef database update --project MediaApp.Infrastructure --startup-project MediaApp.API
```

If no migrations exist:

```bash
dotnet ef migrations add InitialCreate --project MediaApp.Infrastructure --startup-project MediaApp.API
dotnet ef database update --project MediaApp.Infrastructure --startup-project MediaApp.API
```

---

## 4️⃣ Run the Application

Using CLI:

```bash
dotnet run --project MediaApp.API
```

Or open the solution in Visual Studio and press **F5**.

Swagger will be available at:

```
https://localhost:{port}/swagger
```

---

# 🧪 Testing Strategy (Recommended)

- Unit tests for Application layer
- Mock repositories using Moq
- Integration tests for API endpoints
- In-memory database for testing

---

# 🔐 Error Handling

Global exception middleware handles:

- Validation errors
- Not found exceptions
- Business rule violations
- Unhandled exceptions

Returns standardized API responses.

---

# 🚀 Future Improvements

- JWT Authentication
- Role-based Authorization
- Caching (Redis)
- Logging (Serilog)
- Docker support
- CI/CD pipeline
- Health checks
- Rate limiting

---

# 🎯 Summary

This project demonstrates:

- Clean Architecture implementation
- CQRS pattern with MediatR
- Proper separation of concerns
- Enterprise-level structure
- Scalable and maintainable design

---

## 👨‍💻 Author

Developed as part of a Clean Architecture and ASP.NET Core learning project.
