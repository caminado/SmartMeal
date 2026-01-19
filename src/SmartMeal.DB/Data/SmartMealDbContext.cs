using Microsoft.EntityFrameworkCore;
using SmartMealConsoleApp.Models;

namespace SmartMealConsoleApp.Data;

public class SmartMealDbContext : DbContext
{
    public DbSet<MenuItemEntity> MenuItems { get; set; }

    public SmartMealDbContext(DbContextOptions<SmartMealDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItemEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(50);
            entity.Property(e => e.Article).HasMaxLength(50);
            entity.HasIndex(e => e.Article);
        });
        base.OnModelCreating(modelBuilder);
    }
}
