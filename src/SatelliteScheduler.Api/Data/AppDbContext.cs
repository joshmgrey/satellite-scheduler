using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Satellite> Satellites => Set<Satellite>();
    public DbSet<GroundStation> GroundStations => Set<GroundStation>();
    public DbSet<Pass> Passes => Set<Pass>();
    public DbSet<TelemetryReading> TelemetryReadings => Set<TelemetryReading>();
    public DbSet<User> Users => Set<User>();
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
        
        // Pass
        modelBuilder.Entity<Pass>()
            .HasOne(p => p.Satellite)
            .WithMany()
            .HasForeignKey(p => p.SatelliteId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Pass>()
            .HasOne(p => p.GroundStation)
            .WithMany()
            .HasForeignKey(p => p.GroundStationId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Pass>()
            .HasIndex(p => new { p.GroundStationId, p.StartTime });
        
        modelBuilder.Entity<Pass>()
            .Property(p => p.Status)
            .HasConversion<string>();

        // Telemetry Reading
        modelBuilder.Entity<TelemetryReading>()
            .HasOne(t => t.Satellite)
            .WithMany()
            .HasForeignKey(t => t.SatelliteId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<TelemetryReading>()
            .HasIndex(t => new { t.SatelliteId, t.Timestamp });
        
        // User
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();
    }
}