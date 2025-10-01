namespace EFCoreLearning.Core.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    
    // One-to-One relationship
    public UserProfile Profile { get; set; }
    
    // One-to-Many relationship
    public ICollection<Order> Orders { get; set; }
    
    // Many-to-Many relationship
    public ICollection<Course> EnrolledCourses { get; set; }
    public ICollection<UserCourse> UserCourses { get; set; }
    
    public User()
    {
        Orders = new List<Order>();
        EnrolledCourses = new List<Course>();
        UserCourses = new List<UserCourse>();
    }
}