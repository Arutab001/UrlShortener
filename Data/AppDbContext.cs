using Microsoft.EntityFrameworkCore;
using Avtobus1.Models;
namespace Avtobus1.Data;

public class AppDbContext : DbContext
{
    public DbSet<ShortUrl> ShortUrls { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortUrl>()
            .HasIndex(s => s.ShortCode)
            .IsUnique();
    }
}