namespace Ef_Intro.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }

    //Navigation Property
    public UserDetails UserDetails { get; set; }
    public List<Order> Orders { get; set; }


}
