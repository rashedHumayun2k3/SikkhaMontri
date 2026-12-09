using SikkhaMontri.BuildingBlocks.RateLimiting;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Api.Tests.Infrastructure;

namespace SikkhaMontri.Api.Tests.Unit;

public class BdPhoneTests
{
    [Theory]
    [InlineData("01712345678", "+8801712345678")]
    [InlineData("+8801712345678", "+8801712345678")]
    [InlineData("8801712345678", "+8801712345678")]
    [InlineData("01712 345-678", "+8801712345678")]
    [InlineData("1712345678", "+8801712345678")]
    [InlineData("01312345678", "+8801312345678")]
    public void Normalizes_valid_numbers(string input, string expected) => BdPhone.Normalize(input).Should().Be(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("01212345678")] // operator digit must be 3–9
    [InlineData("0171234567")] // too short
    [InlineData("017123456789")] // too long
    [InlineData("+911712345678")]
    public void Rejects_invalid_numbers(string? input) => BdPhone.Normalize(input).Should().BeNull();

    [Fact]
    public void Mask_hides_the_middle() => BdPhone.Mask("+8801712345678").Should().Be("+88017*****678");
}

public class DhakaTimeTests
{
    [Fact]
    public void Day_starts_at_Dhaka_midnight()
    {
        // 2026-12-08 19:00 UTC is 2026-12-09 01:00 in Dhaka
        var utc = new DateTime(2026, 12, 8, 19, 0, 0, DateTimeKind.Utc);
        DhakaTime.Today(utc).Should().Be(new DateOnly(2026, 12, 9));
        DhakaTime.DayStartUtc(utc).Should().Be(new DateTime(2026, 12, 8, 18, 0, 0, DateTimeKind.Utc));
        DhakaTime.NextDayStartUtc(utc).Should().Be(new DateTime(2026, 12, 9, 18, 0, 0, DateTimeKind.Utc));
    }

    [Theory]
    [InlineData(2026, 12, 12, 2026, 12, 12)] // Saturday
    [InlineData(2026, 12, 18, 2026, 12, 12)] // Friday
    [InlineData(2026, 12, 13, 2026, 12, 12)] // Sunday
    public void Week_runs_Saturday_to_Friday(int y, int m, int d, int wy, int wm, int wd)
    {
        var noonDhaka = new DateTime(y, m, d, 6, 0, 0, DateTimeKind.Utc);
        DhakaTime.WeekStart(noonDhaka).Should().Be(new DateOnly(wy, wm, wd));
    }
}

public class PublicIdTests
{
    [Fact]
    public void Has_prefix_and_length()
    {
        var id = PublicId.New("u");
        id.Should().MatchRegex("^u_[0-9A-Za-z]{8}$");
        PublicId.New("u").Should().NotBe(id);
    }
}

public class RateLimitStoreTests
{
    [Fact]
    public void Allows_up_to_the_limit_then_resets_after_the_window()
    {
        var clock = new TestClock();
        var store = new InMemoryRateLimitStore(clock);
        for (var i = 0; i < 3; i++) store.Hit("k", 3, TimeSpan.FromMinutes(10)).Allowed.Should().BeTrue();
        var blocked = store.Hit("k", 3, TimeSpan.FromMinutes(10));
        blocked.Allowed.Should().BeFalse();
        blocked.RetryAfter.Should().BeGreaterThan(TimeSpan.FromMinutes(9));

        clock.Offset = TimeSpan.FromMinutes(11);
        store.Hit("k", 3, TimeSpan.FromMinutes(10)).Allowed.Should().BeTrue();
    }
}
