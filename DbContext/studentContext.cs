using Microsoft.EntityFrameworkCore;

public class StudentsContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=BooksDb;Username=;Password=");
    }
}