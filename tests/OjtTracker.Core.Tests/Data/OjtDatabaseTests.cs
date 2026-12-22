using OjtTracker.Core.Data;
using OjtTracker.Core.Models;

namespace OjtTracker.Core.Tests.Data;

public sealed class OjtDatabaseTests : IAsyncLifetime
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"ojt-{Guid.NewGuid():N}.db3");
    private OjtDatabase _db = null!;

    public Task InitializeAsync()
    {
        _db = new OjtDatabase(_path);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _db.CloseAsync();
        File.Delete(_path);
    }

    private static DayRecord FullDay(string date) => new() { Date = date, AmIn = 480, AmOut = 720, PmIn = 780, PmOut = 1020 };

    [Fact]
    public async Task A_day_survives_reopening_the_app()
    {
        Assert.Null(await _db.SaveDayAsync(FullDay("2026-12-21")));
        await _db.CloseAsync();
        _db = new OjtDatabase(_path);

        var day = await _db.GetDayAsync(new DateOnly(2026, 12, 21));
        Assert.Equal((480, 720, 780, 1020), (day.AmIn, day.AmOut, day.PmIn, day.PmOut));
    }

    [Fact]
    public async Task An_unrecorded_day_comes_back_blank()
    {
        var day = await _db.GetDayAsync(new DateOnly(2026, 12, 21));
        Assert.Equal("2026-12-21", day.Date);
        Assert.False(day.HasTimes);
    }

    [Fact]
    public async Task Saving_a_day_twice_keeps_one_row()
    {
        await _db.SaveDayAsync(FullDay("2026-12-21"));
        await _db.SaveDayAsync(FullDay("2026-12-21"));
        Assert.Equal(480, await _db.GetTotalRenderedAsync());
    }

    [Fact]
    public async Task An_invalid_day_is_refused_and_not_stored()
    {
        Assert.NotNull(await _db.SaveDayAsync(new DayRecord { Date = "2026-12-21", AmIn = 720, AmOut = 480 }));
        Assert.False((await _db.GetDayAsync(new DateOnly(2026, 12, 21))).HasTimes);
    }

    [Fact]
    public async Task Clearing_a_day_removes_it()
    {
        await _db.SaveDayAsync(FullDay("2026-12-21"));
        await _db.SaveDayAsync(new DayRecord { Date = "2026-12-21" });
        Assert.Empty(await _db.GetMonthAsync(2026, 12));
    }

    [Fact]
    public async Task A_month_has_only_its_own_days_in_order()
    {
        foreach (var date in new[] { "2026-12-31", "2026-12-01", "2026-11-30", "2027-01-01" })
            await _db.SaveDayAsync(FullDay(date));

        Assert.Equal(["2026-12-01", "2026-12-31"], (await _db.GetMonthAsync(2026, 12)).Select(d => d.Date));
    }

    [Fact]
    public async Task Settings_start_with_defaults_and_are_kept()
    {
        var settings = await _db.GetSettingsAsync();
        Assert.Equal(486, settings.RequiredHours);

        settings.Name = "Sample Trainee";
        settings.SaturdayAmIn = 480;
        settings.SaturdayAmOut = 780;
        Assert.Null(await _db.SaveSettingsAsync(settings));

        var saved = await _db.GetSettingsAsync();
        Assert.Equal(("Sample Trainee", 780), (saved.Name, saved.SaturdayAmOut));
    }

    [Fact]
    public async Task Bad_settings_are_refused()
    {
        Assert.NotNull(await _db.SaveSettingsAsync(new OjtSettings { RequiredHours = 0 }));
        Assert.NotNull(await _db.SaveSettingsAsync(new OjtSettings { RegularAmOut = null }));
        Assert.NotNull(await _db.SaveSettingsAsync(new OjtSettings { SaturdayAmIn = 480 }));
    }
}
