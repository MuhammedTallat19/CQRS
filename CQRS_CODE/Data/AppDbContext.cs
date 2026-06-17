using CQRS_CODE;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


}