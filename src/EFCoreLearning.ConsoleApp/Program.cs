using EFCoreLearning.ConsoleApp.Examples;
using EFCoreLearning.Core.Interfaces;
using EFCoreLearning.Infrastructure.Data;
using EFCoreLearning.Infrastructure.Repositories;
using EFCoreLearning.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Setup DI
var services = new ServiceCollection();

// Add logging
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});

services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=EFCoreLearning.db"));

services.AddAutoMapper(typeof(AutoMapperProfile));

services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<IUserService, UserService>();
services.AddScoped<ICourseService, CourseService>();

var serviceProvider = services.BuildServiceProvider();

// Get services
var userService = serviceProvider.GetRequiredService<IUserService>();
var courseService = serviceProvider.GetRequiredService<ICourseService>();
var context = serviceProvider.GetRequiredService<AppDbContext>();

// Ensure database is created with seed data
context.Database.EnsureCreated();

var efCoreFeaturesLogger = serviceProvider.GetRequiredService<ILogger<EFCoreFeatures>>();
var linqExamplesLogger = serviceProvider.GetRequiredService<ILogger<LinqExamples>>();

// Create examples
var efCoreFeatures = new EFCoreFeatures(context, userService, efCoreFeaturesLogger);
var linqExamples = new LinqExamples(context, courseService, linqExamplesLogger);

// Run examples
await efCoreFeatures.RunAllExamples();
await linqExamples.RunAllExamples();
