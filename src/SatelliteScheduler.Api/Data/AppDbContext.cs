using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Satellite> Satellites => Set<Satellite>();
    public DbSet<GroundStation> GroundStations => Set<GroundStation>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Satellite
        modelBuilder.Entity<Satellite>()
            .HasIndex(s => s.NoradId)
            .IsUnique();
        
        modelBuilder.Entity<Satellite>()
            .Property(s => s.OrbitType)
            .HasConversion<string>();

        modelBuilder.Entity<Satellite>()
            .Property(s => s.Status)
            .HasConversion<string>();
        
        // Ground Station
        modelBuilder.Entity<GroundStation>()
            .HasIndex(g => g.Name)
            .IsUnique();

        modelBuilder.Entity<GroundStation>()
            .Property(g => g.AntennaBand)
            .HasConversion<string>();
    }
}