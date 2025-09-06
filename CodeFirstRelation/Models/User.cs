namespace CodeFirstRelation.Models;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    public List<Post> Posts { get; set; }
}