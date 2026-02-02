namespace Ef_Intro.Entities;

public class UserDetails
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime Birthday { get; set; }
    //Foreign Key
    public int UserId { get; set; }
    //Navigation Property
    public User User { get; set; }
}
