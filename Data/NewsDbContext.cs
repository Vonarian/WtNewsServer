using Microsoft.EntityFrameworkCore;
using WtNewsServer.Models;

namespace WtNewsServer.Data;

public class NewsDbContext(DbContextOptions<NewsDbContext> options) : DbContext(options)
{
    public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NewsArticle>().HasIndex(n => n.Link).IsUnique(); // UNIQUE INDEX
    }
}