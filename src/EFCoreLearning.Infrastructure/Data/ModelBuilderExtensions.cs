using EFCoreLearning.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Infrastructure.Data;

public static class ModelBuilderExtensions
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Programming", Description = "Programming courses", CreatedAt = DateTime.UtcNow, RowVersion = new byte[] { 1 } },
            new Category { Id = 2, Name = "Design", Description = "Design courses", CreatedAt = DateTime.UtcNow, RowVersion = new byte[] { 1 } },
            new Category { Id = 3, Name = "Business", Description = "Business courses", CreatedAt = DateTime.UtcNow, RowVersion = new byte[] { 1 } }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                Id = 1, 
                Name = "Programming Basics Book", 
                Description = "Learn programming fundamentals", 
                Price = 29.99m, 
                Stock = 100, 
                CategoryId = 1,
                
            },
            new Product 
            { 
                Id = 2, 
                Name = "Design Patterns Book", 
                Description = "Master design patterns", 
                Price = 39.99m, 
                Stock = 75, 
                CategoryId = 2,
                
            }
        );

        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = 1, 
                Username = "john_doe", 
                Email = "john@example.com",
                
            },
            new User 
            { 
                Id = 2, 
                Username = "jane_doe", 
                Email = "jane@example.com",
                
            },
            new User 
            { 
                Id = 3, 
                Username = "bob_smith", 
                Email = "bob@example.com",
                
            }
        );

        // Seed User Profiles
        modelBuilder.Entity<UserProfile>().HasData(
            new UserProfile 
            { 
                Id = 1, 
                FirstName = "John", 
                LastName = "Doe", 
                DateOfBirth = new DateTime(1990, 1, 1),
                UserId = 1,
                CreatedAt = DateTime.UtcNow 
            },
            new UserProfile 
            { 
                Id = 2, 
                FirstName = "Jane", 
                LastName = "Doe", 
                DateOfBirth = new DateTime(1992, 5, 15),
                UserId = 2,
                
            },
            new UserProfile 
            { 
                Id = 3, 
                FirstName = "Bob", 
                LastName = "Smith", 
                DateOfBirth = new DateTime(1985, 8, 22),
                UserId = 3,
                
            }
        );

        // Seed Courses
        modelBuilder.Entity<Course>().HasData(
            new Course 
            { 
                Id = 1, 
                Name = "C# Fundamentals", 
                Description = "Learn C# programming from scratch", 
                Price = 99.99m,
                
            },
            new Course 
            { 
                Id = 2, 
                Name = "EF Core Mastery", 
                Description = "Master Entity Framework Core", 
                Price = 149.99m,
                
            },
            new Course 
            { 
                Id = 3, 
                Name = "ASP.NET Core Web API", 
                Description = "Build modern web APIs", 
                Price = 199.99m,
                
            },
            new Course 
            { 
                Id = 4, 
                Name = "Azure Fundamentals", 
                Description = "Get started with Microsoft Azure", 
                Price = 149.99m,
                CreatedAt = DateTime.UtcNow 
            }
        );

        // Seed UserCourses
        modelBuilder.Entity<UserCourse>().HasData(
            new UserCourse 
            { 
                Id = 1, 
                UserId = 1, 
                CourseId = 1, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-30),
                Progress = 0.75m,
                Notes = "Great progress in C# fundamentals",
                
            },
            new UserCourse 
            { 
                Id = 2, 
                UserId = 1, 
                CourseId = 2, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-15),
                Progress = 0.25m,
                Notes = "Starting with EF Core",
                
            },
            new UserCourse 
            { 
                Id = 3, 
                UserId = 2, 
                CourseId = 2, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-45),
                Progress = 1.0m,
                CompletionDate = DateTime.UtcNow.AddDays(-5),
                Notes = "Completed the course with excellence",
                
            },
            new UserCourse 
            { 
                Id = 4, 
                UserId = 2, 
                CourseId = 3, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-10),
                Progress = 0.1m,
                Notes = "Just started Web API course",
                
            },
            new UserCourse 
            { 
                Id = 5, 
                UserId = 3, 
                CourseId = 1, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-60),
                Progress = 1.0m,
                CompletionDate = DateTime.UtcNow.AddDays(-30),
                Notes = "Successfully completed C# fundamentals",
                
            },
            new UserCourse 
            { 
                Id = 6, 
                UserId = 3, 
                CourseId = 3, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-25),
                Progress = 0.6m,
                Notes = "Making good progress in Web API development",
                
            },
            new UserCourse 
            { 
                Id = 7, 
                UserId = 3, 
                CourseId = 4, 
                EnrollmentDate = DateTime.UtcNow.AddDays(-5),
                Progress = 0.15m,
                Notes = "Learning Azure basics",
                
            }
        );

        // Seed Orders
        modelBuilder.Entity<Order>().HasData(
            new Order 
            { 
                Id = 1, 
                OrderDate = DateTime.UtcNow.AddDays(-5), 
                TotalAmount = 139.98m, 
                UserId = 1,
                CreatedAt = DateTime.UtcNow 
            },
            new Order 
            { 
                Id = 2, 
                OrderDate = DateTime.UtcNow.AddDays(-3), 
                TotalAmount = 199.99m, 
                UserId = 2,
                
            }
        );

        // Seed Order Items
        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem 
            { 
                Id = 1, 
                Quantity = 2, 
                UnitPrice = 29.99m, 
                OrderId = 1, 
                ProductId = 1,
                
            },
            new OrderItem 
            { 
                Id = 2, 
                Quantity = 2, 
                UnitPrice = 39.99m, 
                OrderId = 1, 
                ProductId = 2,
                
            },
            new OrderItem 
            { 
                Id = 3, 
                Quantity = 5, 
                UnitPrice = 39.99m, 
                OrderId = 2, 
                ProductId = 2,
                CreatedAt = DateTime.UtcNow 
            }
        );
    }
}