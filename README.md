# EF Core & LINQ Learning Project

A comprehensive learning project demonstrating Entity Framework Core and LINQ features using Clean Architecture principles.

## � Features

- EF Core: Change Tracking, Concurrency, Global Filters, Multiple Loading Patterns
- LINQ: Advanced Joins, Async Operations, Compiled Queries, Optimizations
- Architecture: Clean Architecture, Repository Pattern, AutoMapper

## � Structure

```
src/
├── EFCoreLearning.Core/           # Domain layer
│   ├── Entities/                  # Domain models
│   ├── Interfaces/                # Abstractions
│   └── DTOs/                      # Data Transfer Objects
├── EFCoreLearning.Infrastructure/ # Infrastructure layer
│   ├── Data/                      # EF Core context
│   ├── Repositories/              # Implementations
│   └── Services/                  # Business logic
└── EFCoreLearning.ConsoleApp/     # Examples
    └── Examples/                  # Demo scenarios
```

## � Sample Code

```csharp
// Advanced LINQ example with compiled query
var getUsersInCourse = EF.CompileQuery(
    (AppDbContext db, int courseId) =>
        db.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.EnrolledStudents)
            .Select(u => new { u.Username, u.Email })
);
```

## � Tech Stack

- .NET 8
- Entity Framework Core 8
- AutoMapper

## 📝 License

MIT