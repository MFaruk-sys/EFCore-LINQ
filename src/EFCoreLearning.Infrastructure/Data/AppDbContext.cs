using EFCoreLearning.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace EFCoreLearning.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<UserCourse> UserCourses { get; set; }

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        ILogger<AppDbContext> logger) : base(options)
    {
        _logger = logger;
        ChangeTracker.StateChanged += ChangeTracker_StateChanged;
        ChangeTracker.Tracked += ChangeTracker_Tracked;
    }

    private readonly ILogger<AppDbContext> _logger;

    private void ChangeTracker_StateChanged(object sender, EntityStateChangedEventArgs e)
    {
        if (e.Entry.Entity is BaseEntity entity)
        {
            _logger.LogInformation("Entity {EntityType} state changed from {OldState} to {NewState}", 
                entity.GetType().Name, e.OldState, e.NewState);
        }
    }

    private void ChangeTracker_Tracked(object sender, EntityTrackedEventArgs e)
    {
        if (e.Entry.Entity is BaseEntity entity)
        {
            _logger.LogInformation("Entity {EntityType} was tracked with state {State}", 
                entity.GetType().Name, e.Entry.State);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure RowVersion for all entities inheriting from BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(e => typeof(BaseEntity).IsAssignableFrom(e.ClrType)))
        {
            modelBuilder.Entity(entityType.ClrType)
                .Property("RowVersion")
                .IsRowVersion()
                .IsConcurrencyToken()
                .ValueGeneratedOnAddOrUpdate();
        }

        // Soft delete global query filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                var propertyMethod = typeof(EF).GetMethod(nameof(EF.Property))?.MakeGenericMethod(typeof(bool));
                var efPropertyCall = System.Linq.Expressions.Expression.Call(
                    propertyMethod!,
                    parameter,
                    System.Linq.Expressions.Expression.Constant("IsDeleted"));
                var notExpression = System.Linq.Expressions.Expression.Not(efPropertyCall);
                var lambda = System.Linq.Expressions.Expression.Lambda(notExpression, parameter);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        // Configure concurrency tokens
        modelBuilder.Entity<User>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<UserProfile>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<Course>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<Order>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<OrderItem>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<Product>().Property(e => e.RowVersion).IsRowVersion();
        modelBuilder.Entity<Category>().Property(e => e.RowVersion).IsRowVersion();

        // Configure relationships
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId);

        modelBuilder.Entity<UserCourse>()
            .Property(e => e.RowVersion).IsRowVersion();

        modelBuilder.Entity<UserCourse>()
            .HasOne(uc => uc.User)
            .WithMany(u => u.UserCourses)
            .HasForeignKey(uc => uc.UserId);

        modelBuilder.Entity<UserCourse>()
            .HasOne(uc => uc.Course)
            .WithMany(c => c.UserCourses)
            .HasForeignKey(uc => uc.CourseId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.EnrolledCourses)
            .WithMany(c => c.EnrolledStudents)
            .UsingEntity<UserCourse>();

        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        // Seed initial data
        modelBuilder.SeedData();

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}