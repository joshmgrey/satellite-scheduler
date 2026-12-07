namespace SatelliteScheduler.Api.Services;

public static class PassScheduling
{
    // Two time windows overlap if each one starts before the other ends.
    // Back-to-back passes (one ends exactly when the next starts) are allowed.
    public static bool Overlaps(DateTime startA, DateTime endA, DateTime startB, DateTime endB) =>
        startA < endB && startB < endA;
}