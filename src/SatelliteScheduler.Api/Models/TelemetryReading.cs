namespace SatelliteScheduler.Api.Models;

public class TelemetryReading
{
    public long Id { get; set; }
    public int SatelliteId { get; set; }
    public Satellite Satellite { get; set; } = null!;
    public DateTime Timestamp { get; set; }
    public double BatteryPercent { get; set; }
    public double TemperatureC { get; set; }
    public double? SignalStrengthDbm { get; set; }
}