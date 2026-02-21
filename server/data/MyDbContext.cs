using Microsoft.EntityFrameworkCore;

namespace server;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("iot_weatherstation");
    }

    public DbSet<Measurement> Measurements { get; set; } = null!;
}