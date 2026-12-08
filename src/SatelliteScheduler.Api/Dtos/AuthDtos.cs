using System.ComponentModel.DataAnnotations;

namespace SatelliteScheduler.Api.Dtos;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(128, MinimumLength = 12)] string Password);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record AuthResponse(string Token, DateTime ExpiresAt, string Username, string Role);