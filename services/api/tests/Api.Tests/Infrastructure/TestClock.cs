using SikkhaMontri.BuildingBlocks.Time;

namespace SikkhaMontri.Api.Tests.Infrastructure;

/// <summary>Real time plus an offset the test can move.</summary>
public sealed class TestClock : IClock
{
    public TimeSpan Offset { get; set; }
    public DateTime UtcNow => DateTime.UtcNow + Offset;
}
