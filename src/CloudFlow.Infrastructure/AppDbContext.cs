using CloudFlow.Application;
using CloudFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace CloudFlow.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<IntegrationLog> IntegrationLogs => Set<IntegrationLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.HasData(
                new Product { Id = 1, Name = "Keyboard", Price = 45m, Stock = 50 },
                new Product { Id = 2, Name = "Mouse", Price = 20m, Stock = 100 },
                new Product { Id = 3, Name = "Monitor", Price = 180m, Stock = 15 });
        });
        b.Entity<Order>(e =>
        {
            e.Property(o => o.CustomerEmail).HasMaxLength(256);
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(o => o.Total).HasPrecision(18, 2);
        });
        b.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        b.Entity<IntegrationLog>().Property(l => l.CorrelationId).HasMaxLength(100);
    }
}
