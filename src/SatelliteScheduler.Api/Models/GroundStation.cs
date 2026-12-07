namespace SatelliteScheduler.Api.Models;

public enum AntennaBand { UHF, SBand, XBand, KaBand }

public class GroundStation
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public AntennaBand AntennaBand { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}