namespace SatelliteScheduler.Api.Models;

public enum PassStatus { Scheduled, Completed, Missed, Cancelled }

public class Pass
{
    public int Id { get; set; }
    public int SatelliteId { get; set; }
    public Satellite Satellite { get; set; } = null!;
    public int GroundStationId { get; set; }
    public GroundStation GroundStation { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public PassStatus Status { get; set; } = PassStatus.Scheduled;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}