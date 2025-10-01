namespace EFCoreLearning.Core.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    
    // One-to-Many relationship with User
    public int UserId { get; set; }
    public User User { get; set; }
    
    // One-to-Many relationship with OrderItems
    public ICollection<OrderItem> OrderItems { get; set; }
    
    public Order()
    {
        OrderItems = new List<OrderItem>();
    }
}