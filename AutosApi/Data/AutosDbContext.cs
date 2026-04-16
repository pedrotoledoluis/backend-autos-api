using AutosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutosApi.Data;

public class AutosDbContext : DbContext
{
    public AutosDbContext(DbContextOptions<AutosDbContext> options) : base(options) { }

    public DbSet<Auto> Autos => Set<Auto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auto>(e =>
        {
            e.ToTable("Autos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Precio).HasColumnType("decimal(18,2)");
            e.Property(x => x.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");
        });
    }
}
