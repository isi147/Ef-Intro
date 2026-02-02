namespace Ef_Intro.Entities;

public class Product
{
    //Primary Key
    public int Id { get; set; } // Default Convention for Primary Key olmasi ucun Id,ID veya <ClassName(Product)>Id olmalidir.
    public string Name { get; set; }
    public decimal Price { get; set; }

    //Foreign Key
    public int CategoryId { get; set; }// Foreign Key Default Convention - <Navigation Property Name><Primary Key Name> seklinde olmalidir.
    //Navigation Property
    public Category Category { get; set; }
    public List<Order> Orders { get; set; }

}
