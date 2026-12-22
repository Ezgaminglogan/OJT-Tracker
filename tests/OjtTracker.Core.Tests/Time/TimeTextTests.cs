using OjtTracker.Core.Time;

namespace OjtTracker.Core.Tests.Time;

public class TimeTextTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData(0, "12:00")]
    [InlineData(485, "8:05")]
    [InlineData(720, "12:00")]
    [InlineData(1020, "5:00")]
    [InlineData(1440, "12:00")] // 11:53 PM counted to the nearest quarter hour
    public void Clock_uses_twelve_hour_time(int? minutes, string expected) =>
        Assert.Equal(expected, TimeText.Clock(minutes));

    [Theory]
    [InlineData(485, "8:05 AM")]
    [InlineData(720, "12:00 PM")]
    public void Clock_with_period(int minutes, string expected) =>
        Assert.Equal(expected, TimeText.ClockWithPeriod(minutes));

    [Theory]
    [InlineData(0, "0h")]
    [InlineData(45, "45m")]
    [InlineData(480, "8h")]
    [InlineData(495, "8h 15m")]
    [InlineData(74100, "1,235h")]
    public void Duration_drops_empty_parts(int minutes, string expected) =>
        Assert.Equal(expected, TimeText.Duration(minutes));

    [Theory]
    [InlineData("08:05", 485)]
    [InlineData("17:00:00", 1020)]
    [InlineData("", null)]
    [InlineData("nope", null)]
    public void Reads_time_inputs(string value, int? expected) =>
        Assert.Equal(expected, TimeText.FromInput(value));

    [Fact]
    public void Writes_time_inputs()
    {
        Assert.Equal("08:05", TimeText.ToInput(485));
        Assert.Equal("", TimeText.ToInput(null));
    }
}
