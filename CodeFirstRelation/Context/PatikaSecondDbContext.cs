using CodeFirstRelation.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstRelation.Context;
 
public class PatikaSecondDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Post> Posts { get; set; }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=PatikaCodeFirstDb2;User Id=sa;Password=Ahmet.123;Encrypt=True;TrustServerCertificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
}