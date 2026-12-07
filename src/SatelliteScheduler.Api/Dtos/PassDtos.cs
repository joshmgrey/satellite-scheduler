using System.ComponentModel.DataAnnotations;
using SatelliteScheduler.Api.Models;

namespace SatelliteScheduler.Api.Dtos;

public record CreatePassRequest(
    int SatelliteId,
    int GroundStationId,
    DateTime StartTime,
    DateTime EndTime) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "EndTime must be after StartTime.",
                [nameof(EndTime)]);
        }
    }
}

public record PassResponse(
    int Id,
    int SatelliteId,
    string SatelliteName,
    int GroundStationId,
    string GroundStationName,
    DateTime StartTime,
    DateTime EndTime,
    PassStatus Status);