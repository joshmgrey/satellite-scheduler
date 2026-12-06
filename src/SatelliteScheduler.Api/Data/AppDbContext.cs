using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Satellite> Satellites => Set<Satellite>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Satellite>()
            .HasIndex(s => s.noradId)
            .IsUnique();
        
        modelBuilder.Entity<Satellite>()
            .Property(s => s.OrbitType)
            .HasConversion<string>();
        modelBuilder.Entity<Satellite>()
            .Property(s => s.Status)
            .HasConversion<string>();
    }
}