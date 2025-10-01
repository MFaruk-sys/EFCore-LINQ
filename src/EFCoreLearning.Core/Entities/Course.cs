namespace EFCoreLearning.Core.Entities;

public class Course : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    
    // Many-to-Many relationship
    public ICollection<User> EnrolledStudents { get; set; }
    public ICollection<UserCourse> UserCourses { get; set; }
    
    public Course()
    {
        EnrolledStudents = new List<User>();
        UserCourses = new List<UserCourse>();
    }
}