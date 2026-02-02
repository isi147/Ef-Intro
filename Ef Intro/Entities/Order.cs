namespace Ef_Intro.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    //Foreign Key
    public int UserId { get; set; }
    //Navigation Property
    public User User { get; set; }
    public IEnumerable<Product> Products { get; set; }
}
