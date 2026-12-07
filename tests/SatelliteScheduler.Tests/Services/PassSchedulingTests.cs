using SatelliteScheduler.Api.Services;

namespace SatelliteScheduler.Tests.Services;

public class PassSchedulingTests
{
    private static readonly DateTime Base = new(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);

    private static DateTime At(int minutes) => Base.AddMinutes(minutes);

    [Theory]
    [InlineData(0, 15, 10, 20)] // B starts inside A
    [InlineData(10, 20, 0, 15)] // A starts inside B
    [InlineData(0, 30, 10, 20)] // B fully inside A
    [InlineData(10, 20, 0, 30)] // A fully inside B
    [InlineData(0, 15, 0, 15)] // identical windows
    public void Overlaps_ReturnsTrue_WhenWindowsOverlap(int startA, int endA, int startB, int endB)
    {
        var result = PassScheduling.Overlaps(At(startA), At(endA), At(startB), At(endB));

        Assert.True(result);
    }

    [Theory]
    [InlineData(0, 15, 15, 30)] // back-to-back: B starts exactly when A ends
    [InlineData(15, 30, 0, 15)] // back-to-back, reversed
    [InlineData(0, 10, 20, 30)] // gap between windows
    [InlineData(20, 30, 0, 10)] // gap, reversed
    public void Overlaps_ReturnsFalse_WhenWindowsDoNotOverlap(int startA, int endA, int startB, int endB)
    {
        var result = PassScheduling.Overlaps(At(startA), At(endA), At(startB), At(endB));

        Assert.False(result);
    }
}