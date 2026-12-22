using OjtTracker.Core.Models;
using OjtTracker.Core.Time;

namespace OjtTracker.Core.Tests.Time;

public class DtrCalculatorTests
{
    // 2026-12-21 is a Monday, 26 a Saturday, 27 a Sunday.
    private const string Monday = "2026-12-21";
    private const string Saturday = "2026-12-26";
    private const string Sunday = "2026-12-27";
    private static readonly DateOnly Later = new(2026, 12, 31);

    private static int At(int hour, int minute = 0) => hour * 60 + minute;

    private static DayRecord Day(string date, int? amIn = null, int? amOut = null, int? pmIn = null, int? pmOut = null) =>
        new() { Date = date, AmIn = amIn, AmOut = amOut, PmIn = pmIn, PmOut = pmOut };

    [Fact]
    public void Rendered_adds_morning_and_afternoon() =>
        Assert.Equal(At(8, 15), DtrCalculator.Rendered(Day(Monday, At(7, 45), At(12), At(13), At(17))));

    [Fact]
    public void Rendered_ignores_a_session_without_time_out() =>
        Assert.Equal(At(4), DtrCalculator.Rendered(Day(Monday, At(8), At(12), At(13))));

    [Fact]
    public void Undertime_is_zero_for_a_full_day() =>
        Assert.Equal(0, DtrCalculator.Undertime(Day(Monday, At(8), At(12), At(13), At(17)), new(), Later));

    [Fact]
    public void Undertime_counts_late_arrival_and_early_departure() =>
        Assert.Equal(45, DtrCalculator.Undertime(Day(Monday, At(8, 15), At(12), At(13), At(16, 30)), new(), Later));

    [Fact]
    public void Undertime_is_not_offset_by_staying_late() =>
        Assert.Equal(30, DtrCalculator.Undertime(Day(Monday, At(8, 30), At(12), At(13), At(19)), new(), Later));

    [Fact]
    public void Undertime_counts_a_missed_afternoon() =>
        Assert.Equal(At(4), DtrCalculator.Undertime(Day(Monday, At(8), At(12)), new(), Later));

    [Fact]
    public void Undertime_waits_until_today_is_finished() =>
        Assert.Null(DtrCalculator.Undertime(Day(Monday, At(8), At(12)), new(), new DateOnly(2026, 12, 21)));

    [Fact]
    public void Undertime_is_unknown_when_a_time_out_is_missing() =>
        Assert.Null(DtrCalculator.Undertime(Day(Monday, At(8), At(12), At(13)), new(), Later));

    [Fact]
    public void Undertime_is_blank_when_nothing_was_recorded() =>
        Assert.Null(DtrCalculator.Undertime(Day(Monday), new(), Later));

    [Fact]
    public void Saturday_without_official_hours_has_no_undertime() =>
        Assert.Equal(0, DtrCalculator.Undertime(Day(Saturday, At(9), At(10)), new(), Later));

    [Fact]
    public void Saturday_uses_its_own_official_hours()
    {
        var settings = new OjtSettings { SaturdayAmIn = At(8), SaturdayAmOut = At(13) };
        Assert.Equal(At(1), DtrCalculator.Undertime(Day(Saturday, At(8), At(12)), settings, Later));
    }

    [Fact]
    public void Sunday_never_has_undertime() =>
        Assert.Equal(0, DtrCalculator.Undertime(Day(Sunday, At(9), At(10)), new(), Later));

    [Theory]
    [InlineData(1, 7, 22, 7, 22)]
    [InlineData(15, 7, 22, 7, 15)]
    [InlineData(15, 7, 7, 7, 0)]
    [InlineData(15, 7, 8, 7, 15)]
    [InlineData(15, 7, 53, 8, 0)]
    [InlineData(30, 7, 14, 7, 0)]
    [InlineData(30, 7, 22, 7, 30)]
    [InlineData(30, 7, 45, 8, 0)]
    public void Times_count_to_the_nearest_step(int step, int hour, int minute, int countedHour, int countedMinute) =>
        Assert.Equal(At(countedHour, countedMinute), DtrCalculator.Counted(Day(Monday, At(hour, minute)), step).AmIn);

    [Fact]
    public void Counting_leaves_the_recorded_day_alone()
    {
        var day = Day(Monday, At(7, 53), At(12, 4), At(12, 56), At(17, 22));
        day.Note = "Field work";

        var counted = DtrCalculator.Counted(day, 15);

        Assert.Equal((At(8), At(12), At(13), At(17, 15)), (counted.AmIn, counted.AmOut, counted.PmIn, counted.PmOut));
        Assert.Equal((Monday, "Field work"), (counted.Date, counted.Note));
        Assert.Equal((At(7, 53), At(17, 22)), (day.AmIn, day.PmOut));
        Assert.Null(DtrCalculator.Counted(Day(Monday, At(8)), 15).AmOut);
    }

    [Fact]
    public void Punches_follow_the_four_columns()
    {
        var day = Day(Monday);
        foreach (var (now, expected) in new[] { (At(8), Punch.AmIn), (At(12), Punch.AmOut), (At(13), Punch.PmIn), (At(17), Punch.PmOut) })
        {
            Assert.Equal(expected, DtrCalculator.NextPunch(day, now));
            DtrCalculator.Apply(day, expected, now);
        }
        Assert.Null(DtrCalculator.NextPunch(day, At(18)));
        Assert.Equal(At(8), DtrCalculator.Rendered(day));
    }

    [Fact]
    public void A_punch_can_be_undone()
    {
        var day = Day(Monday, At(8), At(12));
        DtrCalculator.Apply(day, Punch.AmOut, null);
        Assert.Equal(Punch.AmOut, DtrCalculator.NextPunch(day, At(12)));
    }

    [Fact]
    public void First_punch_at_noon_or_later_goes_to_the_afternoon()
    {
        var day = Day(Monday);
        Assert.Equal(Punch.PmIn, DtrCalculator.NextPunch(day, At(12)));
        DtrCalculator.Apply(day, Punch.PmIn, At(12));
        Assert.Equal(Punch.PmOut, DtrCalculator.NextPunch(day, At(17)));
    }

    [Fact]
    public void Valid_days_pass()
    {
        Assert.Null(DtrCalculator.Validate(null, null, null, null));
        Assert.Null(DtrCalculator.Validate(At(8), null, null, null));
        Assert.Null(DtrCalculator.Validate(null, null, At(13), At(17)));
        Assert.Null(DtrCalculator.Validate(At(8), At(12), At(12), At(17)));
    }

    [Fact]
    public void Invalid_days_are_explained()
    {
        Assert.NotNull(DtrCalculator.Validate(null, At(12), null, null));
        Assert.NotNull(DtrCalculator.Validate(null, null, null, At(17)));
        Assert.NotNull(DtrCalculator.Validate(At(8), At(8), null, null));
        Assert.NotNull(DtrCalculator.Validate(null, null, At(17), At(13)));
        Assert.NotNull(DtrCalculator.Validate(At(8), At(13), At(12), At(17)));
        Assert.NotNull(DtrCalculator.Validate(At(8), null, At(13), At(17)));
    }
}
