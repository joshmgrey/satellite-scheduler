using System.ComponentModel.DataAnnotations;

namespace SatelliteScheduler.Api.Dtos;

public record CreateTelemetryRequest(
    DateTime Timestamp,
    [Range(0, 100)] double BatteryPercent,
    [Range(-150, 150)] double TemperatureC,
    [Range(-200, 200)] double? SignalStrengthDbm);

public record TelemetryResponse(
    long Id,
    int SatelliteId,
    DateTime Timestamp,
    double BatteryPercent,
    double TemperatureC,
    double? SignalStrengthDbm);