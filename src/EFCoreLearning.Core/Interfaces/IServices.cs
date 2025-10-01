using EFCoreLearning.Core.DTOs;
using EFCoreLearning.Core.Entities;

namespace EFCoreLearning.Core.Interfaces;

public interface IUserService
{
    Task<UserDto> GetUserByIdAsync(int id);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto> CreateUserAsync(string username, string email);
    Task UpdateUserProfileAsync(int userId, string firstName, string lastName, DateTime dateOfBirth);
    Task EnrollUserInCourseAsync(int userId, int courseId);
}

public interface ICourseService
{
    Task<CourseDto> GetCourseByIdAsync(int id);
    Task<IEnumerable<CourseDto>> GetAllCoursesAsync();
    Task<IEnumerable<CourseDto>> GetPopularCoursesAsync(int count);
    Task<CourseDto> CreateCourseAsync(string name, string description, decimal price);
}

public interface IOrderService
{
    Task<OrderSummaryDto> GetOrderByIdAsync(int id);
    Task<IEnumerable<OrderSummaryDto>> GetUserOrdersAsync(int userId);
    Task<OrderSummaryDto> CreateOrderAsync(int userId, Dictionary<int, int> productQuantities);
}