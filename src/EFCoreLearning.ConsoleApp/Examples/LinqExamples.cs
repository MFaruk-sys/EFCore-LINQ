using EFCoreLearning.Core.DTOs;
using EFCoreLearning.Core.Interfaces;
using EFCoreLearning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EFCoreLearning.ConsoleApp.Examples;

public class LinqExamples
{
    private readonly AppDbContext _context;
    private readonly ICourseService _courseService;
    private readonly ILogger<LinqExamples> _logger;

    public LinqExamples(AppDbContext context, ICourseService courseService, ILogger<LinqExamples> logger)
    {
        _context = context;
        _courseService = courseService;
        _logger = logger;
    }

    public async Task RunAllExamples()
    {
        _logger.LogInformation("\n🔍 Running LINQ Examples\n");
        _logger.LogInformation("Each example demonstrates different LINQ capabilities with EF Core...\n");

        await BasicQueries();
        await AdvancedJoins();
        await GroupingAndAggregation();
        await SetOperations();
        await AsyncOperations();
        await CompiledQueries();
        await ComplexProjections();
        await NavigationQueries();
    }

    private async Task BasicQueries()
    {
        _logger.LogInformation("1️⃣ Basic LINQ Queries");
        _logger.LogInformation("Demonstrating fundamental LINQ operations: Where, OrderBy, Select, etc.");

        // Where with multiple conditions
        var activeExpensiveCourses = await _context.Courses
            .Where(c => !c.IsDeleted && c.Price > 100)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Name, c.Price })
            .ToListAsync();

        _logger.LogInformation($"\n📚 Expensive Courses (>$100):");
        foreach (var course in activeExpensiveCourses)
        {
            _logger.LogInformation($"  • {course.Name}: ${course.Price}");
        }

        // Contains and Any
        var hasAdvancedCourses = await _context.Courses
            .AnyAsync(c => c.Name.Contains("Advanced") || c.Name.Contains("Mastery"));
        
        _logger.LogInformation($"\n🎓 Has advanced courses: {hasAdvancedCourses}");

        // Skip and Take (Pagination)
        var pageSize = 2;
        var page = 1;
        var paginatedUsers = await _context.Users
            .OrderBy(u => u.Username)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new { u.Username, u.Email })
            .ToListAsync();

        _logger.LogInformation($"\n👥 Users (Page {page}):");
        foreach (var user in paginatedUsers)
        {
            _logger.LogInformation($"  • {user.Username} ({user.Email})");
        }
    }

    private async Task AdvancedJoins()
    {
        _logger.LogInformation("\n2️⃣ Advanced Joins");
        _logger.LogInformation("Exploring different types of joins: Left, Inner, Cross, Group joins");

        // Left Join with GroupJoin and SelectMany
        _logger.LogInformation("\n🔄 Left Join - Courses and Students:");
        var courseEnrollments = await _context.Courses
            .GroupJoin(
                _context.Users,
                course => course.Id,
                user => user.EnrolledCourses.Select(c => c.Id).FirstOrDefault(),
                (course, users) => new { Course = course, EnrolledUsers = users })
            .SelectMany(
                x => x.EnrolledUsers.DefaultIfEmpty(),
                (course, user) => new { 
                    CourseName = course.Course.Name, 
                    CoursePrice = course.Course.Price,
                    StudentName = user != null ? user.Username : "No enrollments" 
                })
            .ToListAsync();

        foreach (var enrollment in courseEnrollments)
        {
            _logger.LogInformation($"  • {enrollment.CourseName} (${enrollment.CoursePrice}) - Student: {enrollment.StudentName}");
        }

        // Inner Join using query syntax
        _logger.LogInformation("\n🤝 Inner Join - Users and Their Orders:");
        var userOrders = await (
            from user in _context.Users
            join order in _context.Orders on user.Id equals order.UserId
            select new { 
                Username = user.Username,
                OrderDate = order.OrderDate,
                Amount = order.TotalAmount
            })
            .ToListAsync();

        foreach (var order in userOrders)
        {
            _logger.LogInformation($"  • {order.Username} ordered on {order.OrderDate:d} - ${order.Amount}");
        }
    }

    private async Task GroupingAndAggregation()
    {
        _logger.LogInformation("\n3️⃣ Grouping and Aggregation");
        _logger.LogInformation("Demonstrating GroupBy, Having, and various aggregation functions");

        // Complex grouping with multiple aggregates
        var courseAnalytics = await _context.Courses
            .GroupBy(c => new { PriceRange = c.Price > 100 ? "Premium" : "Standard" })
            .Select(g => new
            {
                PriceCategory = g.Key.PriceRange,
                CourseCount = g.Count(),
                TotalStudents = g.Sum(c => c.EnrolledStudents.Count),
                AveragePrice = g.Average(c => c.Price),
                MinPrice = g.Min(c => c.Price),
                MaxPrice = g.Max(c => c.Price)
            })
            .ToListAsync();

        _logger.LogInformation("\n📊 Course Analytics by Price Category:");
        foreach (var category in courseAnalytics)
        {
            _logger.LogInformation($"\n📍 {category.PriceCategory} Courses:");
            _logger.LogInformation($"  • Number of Courses: {category.CourseCount}");
            _logger.LogInformation($"  • Total Students: {category.TotalStudents}");
            _logger.LogInformation("  • Price Range: ${MinPrice} - ${MaxPrice}", category.MinPrice, category.MaxPrice);
            _logger.LogInformation("  • Average Price: ${AveragePrice:F2}", category.AveragePrice);
        }

        // Grouping with Having clause
        var popularPricePoints = await _context.Courses
            .GroupBy(c => c.Price)
            .Where(g => g.Count() > 1) // Having clause
            .Select(g => new
            {
                Price = g.Key,
                CourseCount = g.Count(),
                Courses = g.Select(c => c.Name)
            })
            .ToListAsync();

        _logger.LogInformation("\n💰 Popular Price Points (Multiple Courses):");
        foreach (var pricePoint in popularPricePoints)
        {
            _logger.LogInformation("\n  Price: ${Price}", pricePoint.Price);
            foreach (var course in pricePoint.Courses)
            {
                _logger.LogInformation("   - {Course}", course);
            }
        }
    }

    private async Task SetOperations()
    {
        _logger.LogInformation("\n4️⃣ Set Operations");
        _logger.LogInformation("Demonstrating Union, Intersect, Except, and Distinct");

        // Get users enrolled in expensive vs affordable courses
        var expensiveStudents = await _context.Courses
            .Where(c => c.Price > 100)
            .SelectMany(c => c.EnrolledStudents)
            .Select(u => u.Username)
            .Distinct()
            .ToListAsync();

        var affordableStudents = await _context.Courses
            .Where(c => c.Price <= 100)
            .SelectMany(c => c.EnrolledStudents)
            .Select(u => u.Username)
            .Distinct()
            .ToListAsync();

        // Students enrolled in both types of courses
        var studentsInBoth = expensiveStudents.Intersect(affordableStudents);
        
        // Students in expensive courses only
        var exclusivelyExpensive = expensiveStudents.Except(affordableStudents);

        // All unique students
        var allStudents = expensiveStudents.Union(affordableStudents);

        _logger.LogInformation("\n👥 Student Enrollment Analysis:");
        _logger.LogInformation("  • Total unique students: {Count}", allStudents.Count());
        _logger.LogInformation("  • Students in both price ranges: {Count}", studentsInBoth.Count());
        _logger.LogInformation("  • Students only in expensive courses: {Count}", exclusivelyExpensive.Count());

        if (studentsInBoth.Any())
        {
            _logger.LogInformation("\n🎯 Students taking both expensive and affordable courses:");
            foreach (var student in studentsInBoth)
            {
                _logger.LogInformation("  • {Student}", student);
            }
        }
    }

    private async Task AsyncOperations()
    {
        _logger.LogInformation("\n5️⃣ Async LINQ Operations");
        _logger.LogInformation("Demonstrating parallel async operations and efficient querying");

        // Execute multiple queries in parallel
        var task1 = _courseService.GetPopularCoursesAsync(5);
        var task2 = _context.Users.CountAsync();
        var task3 = _context.Courses.AverageAsync(c => c.Price);
        var task4 = _context.Orders.SumAsync(o => o.TotalAmount);

        await Task.WhenAll(task1, task2, task3, task4);

        var popularCourses = await task1;
        var totalUsers = await task2;
        var averageCoursePrice = await task3;
        var totalOrderAmount = await task4;

        _logger.LogInformation("\n📊 Parallel Query Results:");
        _logger.LogInformation("  • Popular Courses Count: {Count}", popularCourses.Count());
        _logger.LogInformation("  • Total Users: {TotalUsers}", totalUsers);
        _logger.LogInformation("  • Average Course Price: ${AveragePrice:F2}", averageCoursePrice);
        _logger.LogInformation("  • Total Order Amount: ${TotalAmount:F2}", totalOrderAmount);
    }

    private async Task CompiledQueries()
    {
        _logger.LogInformation("\n6️⃣ Compiled Queries");
        _logger.LogInformation("Using compiled queries for better performance in repeated executions");

        // Define compiled queries
        var getUserWithCourses = EF.CompileQuery(
            (AppDbContext db, string username) =>
                db.Users
                    .Include(u => u.Profile)
                    .Include(u => u.EnrolledCourses)
                    .FirstOrDefault(u => u.Username == username));

        var getCourseSummary = EF.CompileQuery(
            (AppDbContext db, decimal minPrice) =>
                db.Courses
                    .Where(c => c.Price >= minPrice)
                    .Select(c => new
                    {
                        c.Name,
                        c.Price,
                        StudentCount = c.EnrolledStudents.Count
                    })
                    .OrderByDescending(c => c.StudentCount));

        // Use compiled queries
        _logger.LogInformation("\n🔍 Using Compiled Queries:");
        
        var user = getUserWithCourses(_context, "john_doe");
        if (user != null)
        {
            _logger.LogInformation("\n👤 User Profile:");
            _logger.LogInformation("  • Username: {Username}", user.Username);
            _logger.LogInformation("  • Full Name: {FirstName} {LastName}", user.Profile?.FirstName, user.Profile?.LastName);
            _logger.LogInformation($"  • Enrolled Courses: {user.EnrolledCourses.Count}");
        }

        var premiumCourses = getCourseSummary(_context, 100).ToList();
        _logger.LogInformation("\n💎 Premium Courses Summary:");
        foreach (var course in premiumCourses)
        {
            _logger.LogInformation($"  • {course.Name}: ${course.Price} ({course.StudentCount} students)");
        }
    }

    private async Task ComplexProjections()
    {
        _logger.LogInformation("\n7️⃣ Complex Projections");
        _logger.LogInformation("Demonstrating advanced projections and calculations");

        var courseStats = await _context.Courses
            .Select(c => new
            {
                c.Name,
                c.Price,
                StudentCount = c.EnrolledStudents.Count,
                Revenue = c.Price * c.EnrolledStudents.Count,
                TopStudents = c.EnrolledStudents
                    .OrderBy(s => s.Username)
                    .Take(2)
                    .Select(s => s.Username),
                HasAdvancedContent = c.Name.Contains("Advanced") || c.Price > 150
            })
            .ToListAsync();

        _logger.LogInformation("\n📈 Course Statistics:");
        foreach (var stat in courseStats)
        {
            _logger.LogInformation($"\n📚 {stat.Name}");
            _logger.LogInformation($"  • Price: ${stat.Price}");
            _logger.LogInformation($"  • Students: {stat.StudentCount}");
            _logger.LogInformation($"  • Potential Revenue: ${stat.Revenue}");
            _logger.LogInformation($"  • Sample Students: {string.Join(", ", stat.TopStudents)}");
            _logger.LogInformation($"  • Advanced Content: {(stat.HasAdvancedContent ? "Yes" : "No")}");
        }
    }

    private async Task NavigationQueries()
    {
        _logger.LogInformation("\n8️⃣ Navigation Property Queries");
        _logger.LogInformation("Demonstrating efficient querying through entity relationships");

        // Query through multiple levels of navigation properties
        var userOrderSummary = await _context.Users
            .Where(u => u.Orders.Any())
            .Select(u => new
            {
                u.Username,
                OrderCount = u.Orders.Count,
                TotalSpent = u.Orders.Sum(o => o.TotalAmount),
                MostExpensiveOrder = u.Orders.Max(o => o.TotalAmount),
                RecentOrders = u.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(2)
                    .Select(o => new
                    {
                        o.OrderDate,
                        o.TotalAmount,
                        ItemCount = o.OrderItems.Count
                    })
            })
            .ToListAsync();

        _logger.LogInformation("\n🛒 User Order Analysis:");
        foreach (var summary in userOrderSummary)
        {
            _logger.LogInformation($"\n👤 {summary.Username}");
            _logger.LogInformation($"  • Total Orders: {summary.OrderCount}");
            _logger.LogInformation($"  • Total Spent: ${summary.TotalSpent:F2}");
            _logger.LogInformation($"  • Largest Order: ${summary.MostExpensiveOrder:F2}");
            
            _logger.LogInformation("  • Recent Orders:");
            foreach (var order in summary.RecentOrders)
            {
                _logger.LogInformation($"    - {order.OrderDate:d}: ${order.TotalAmount:F2} ({order.ItemCount} items)");
            }
        }
    }
}