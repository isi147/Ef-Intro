namespace Ef_Intro.Entities;

public class Category
{
    //Primary Key
    public int Id { get; set; }
    public string Name { get; set; }

    //Navigation Property
    public List<Product> Products { get; set; }
}
