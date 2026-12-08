using SatelliteScheduler.Api.Dtos;

namespace SatelliteScheduler.Api.Services.Interfaces;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}