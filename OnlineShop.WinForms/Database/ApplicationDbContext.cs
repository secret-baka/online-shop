using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Database;

public sealed class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<OrderLine> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-BS3N3AP\\SQLEXPRESS;Database=OnlineShopDatabase;Integrated Security=true;Encrypt=false;TrustServerCertificate=true");

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
