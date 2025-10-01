using EFCoreLearning.Core.Interfaces;
using EFCoreLearning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EFCoreLearning.ConsoleApp.Examples;

public class EFCoreFeatures
{
    private readonly AppDbContext _context;
    private readonly IUserService _userService;
    private readonly ILogger<EFCoreFeatures> _logger;

    public EFCoreFeatures(AppDbContext context, IUserService userService, ILogger<EFCoreFeatures> logger)
    {
        _context = context;
        _userService = userService;
        _logger = logger;
    }

    public async Task RunAllExamples()
    {
        _logger.LogInformation("\nDemonstrating EF Core Features:\n");

        await ChangeTracking();
        await LoadingPatterns();
        await GlobalFilters();
        await Transactions();
        await ConcurrencyHandling();
    }

    private async Task ChangeTracking()
    {
        _logger.LogInformation("1. Change Tracking Demo");
        
        var user = await _context.Users.FirstAsync();
        _logger.LogInformation("Initial State: {State}", _context.Entry(user).State);

        user.Email = "updated@example.com";
        _logger.LogInformation("After Modification: {State}", _context.Entry(user).State);
        _logger.LogInformation("Email is Modified: {IsModified}", _context.Entry(user).Property(u => u.Email).IsModified);

        var newUser = new Core.Entities.User { Username = "newuser", Email = "new@example.com" };
        await _context.Users.AddAsync(newUser);
        _logger.LogInformation("New User State: {State}", _context.Entry(newUser).State);

        await _context.SaveChangesAsync();
        _logger.LogInformation("After SaveChanges: {State}", _context.Entry(user).State);
    }

    private async Task LoadingPatterns()
    {
        _logger.LogInformation("\n2. Loading Patterns Demo");
        
        // Eager Loading
        var userWithProfile = await _context.Users
            .Include(u => u.Profile)
            .Include(u => u.EnrolledCourses)
            .FirstAsync(u => !u.IsDeleted);
        
        _logger.LogInformation("Eager loaded user: {Username} with {CourseCount} courses", userWithProfile.Username, userWithProfile.EnrolledCourses.Count);

        // Explicit Loading
        var userForExplicitLoading = await _context.Users.FirstAsync(u => !u.IsDeleted);
        await _context.Entry(userForExplicitLoading)
            .Collection(u => u.EnrolledCourses)
            .LoadAsync();
        
        await _context.Entry(userForExplicitLoading)
            .Reference(u => u.Profile)
            .LoadAsync();
        
        _logger.LogInformation("Explicit loaded user: {Username}", userForExplicitLoading.Username);

        // Lazy Loading example would require configuring lazy loading proxies
    }

    private async Task GlobalFilters()
    {
        _logger.LogInformation("\n3. Global Query Filters Demo");

        var initialCount = await _context.Users.CountAsync();
        
        var firstUser = await _context.Users.FirstAsync();
        firstUser.IsDeleted = true;
        await _context.SaveChangesAsync();

        var afterDeleteCount = await _context.Users.CountAsync();
        _logger.LogInformation("Users before soft delete: {Count}", initialCount);
        _logger.LogInformation("Users after soft delete: {Count}", afterDeleteCount);

        // Temporarily ignore the filter
        var allUsersCount = await _context.Users.IgnoreQueryFilters().CountAsync();
        _logger.LogInformation("All users (including soft-deleted): {Count}", allUsersCount);
    }

    private async Task Transactions()
    {
        _logger.LogInformation("\n4. Transactions Demo");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var user = await _userService.CreateUserAsync("transaction_test", "test@example.com");
            await _userService.UpdateUserProfileAsync(user.Id, "Test", "User", DateTime.Now);

            // Simulate some business logic error
            if (DateTime.Now.Second % 2 == 0)
            {
                throw new Exception("Simulated error for transaction demo");
            }

            await transaction.CommitAsync();
            _logger.LogInformation("Transaction committed successfully");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogInformation("Transaction rolled back: {Message}", ex.Message);
        }
    }

    private async Task ConcurrencyHandling()
    {
        _logger.LogInformation("\n5. Concurrency Handling Demo");

        var user = await _context.Users.FirstAsync();
        var concurrentUser = await _context.Users.FirstAsync(u => u.Id == user.Id);

        user.Email = "user1@example.com";
        await _context.SaveChangesAsync();

        try
        {
            concurrentUser.Email = "user2@example.com";
            await _context.SaveChangesAsync();
            _logger.LogInformation("No concurrency conflict occurred");
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogInformation("Concurrency conflict detected!");
            
            // Refresh the entity from the database
            await _context.Entry(concurrentUser).ReloadAsync();
            _logger.LogInformation("Current value in database: {Email}", concurrentUser.Email);
        }
    }
}