using System.ComponentModel.DataAnnotations;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Dtos;

public record CreateSatelliteRequest(
    [Required, StringLength(100)] string Name,
    [Range(1, 999999)] int NoradId,
    OrbitType OrbitType);

public record UpdateSatelliteRequest(
    [Required, StringLength(100)] string Name,
    OrbitType OrbitType,
    SatelliteStatus Status);

public record SatelliteResponse(
    int Id,
    string Name,
    int NoradId,
    OrbitType OrbitType,
    SatelliteStatus Status,
    DateTime CreatedAt);