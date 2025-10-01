namespace EFCoreLearning.Core.Entities;

public class UserProfile : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    
    // One-to-One relationship
    public int UserId { get; set; }
    public User User { get; set; }
}