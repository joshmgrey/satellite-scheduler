namespace SatelliteScheduler.Api.Models;

public enum OrbitType { LEO, MEO, GEO, HEO }
public enum SatelliteStatus { Active, Inactive, Decommissioned }

public class Satellite
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int NoradId { get; set; }
    public OrbitType OrbitType { get; set; }
    public SatelliteStatus Status { get; set; } = SatelliteStatus.Active;
    public DateTime createdAt { get; set; } = DateTime.UtcNow;
}