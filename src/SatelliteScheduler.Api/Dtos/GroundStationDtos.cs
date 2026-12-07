using System.ComponentModel.DataAnnotations;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Dtos;

public record CreateGroundStationRequest(
    [Required, StringLength(100)] string Name,
    [Range(-90, 90)] double Latitude,
    [Range(-180, 180)] double Longitude,
    AntennaBand AntennaBand);

public record UpdateGroundStationRequest(
    [Required, StringLength(100)] string Name,
    [Range(-90, 90)] double Latitude,
    [Range(-180, 180)] double Longitude,
    AntennaBand AntennaBand,
    bool IsActive);

public record GroundStationResponse(
    int Id,
    string Name,
    double Latitude,
    double Longitude,
    AntennaBand AntennaBand,
    bool IsActive,
    DateTime CreatedAt);
    