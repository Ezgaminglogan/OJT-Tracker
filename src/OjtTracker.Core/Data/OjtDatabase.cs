using System.Globalization;
using OjtTracker.Core.Models;
using OjtTracker.Core.Time;
using SQLite;

namespace OjtTracker.Core.Data;

public class OjtDatabase
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly Lazy<Task> _ready;

    public OjtDatabase(string path)
    {
        _connection = new SQLiteAsyncConnection(path);
        _ready = new(() => _connection.CreateTablesAsync<DayRecord, OjtSettings>());
    }

    public static string Key(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public async Task<DayRecord> GetDayAsync(DateOnly date)
    {
        await _ready.Value;
        var key = Key(date);
        return await _connection.FindAsync<DayRecord>(key) ?? new DayRecord { Date = key };
    }

    public async Task<List<DayRecord>> GetMonthAsync(int year, int month)
    {
        await _ready.Value;
        var first = new DateOnly(year, month, 1);
        return await _connection.QueryAsync<DayRecord>(
            "SELECT * FROM DayRecord WHERE Date BETWEEN ? AND ? ORDER BY Date",
            Key(first), Key(first.AddMonths(1).AddDays(-1)));
    }

    /// <summary>Saves the day, or returns why it was refused. A blank day is removed.</summary>
    public async Task<string?> SaveDayAsync(DayRecord day)
    {
        if (DtrCalculator.Validate(day.AmIn, day.AmOut, day.PmIn, day.PmOut) is { } problem)
            return problem;

        day.Note = day.Note.Trim();
        if (!day.HasTimes && day.Note == "")
        {
            await DeleteDayAsync(day.Date);
            return null;
        }

        await _ready.Value;
        await _connection.InsertOrReplaceAsync(day);
        return null;
    }

    public async Task DeleteDayAsync(string date)
    {
        await _ready.Value;
        await _connection.DeleteAsync<DayRecord>(date);
    }

    public async Task<int> GetTotalRenderedAsync()
    {
        var step = (await GetSettingsAsync()).MinuteStep;
        return (await _connection.Table<DayRecord>().ToListAsync()).Sum(day => DtrCalculator.Rendered(DtrCalculator.Counted(day, step)));
    }

    public async Task<OjtSettings> GetSettingsAsync()
    {
        await _ready.Value;
        return await _connection.FindAsync<OjtSettings>(1) ?? new OjtSettings();
    }

    /// <summary>Saves the settings, or returns why they were refused.</summary>
    public async Task<string?> SaveSettingsAsync(OjtSettings s)
    {
        if (s.RequiredHours is < 1 or > 10_000)
            return "Required hours must be between 1 and 10,000.";
        if (s.MinuteStep is not (1 or 15 or 30))
            return "Choose how minutes are counted.";
        if (OfficialHoursProblem(s.RegularAmIn, s.RegularAmOut, s.RegularPmIn, s.RegularPmOut) is { } regular)
            return $"Regular days: {regular}";
        if (OfficialHoursProblem(s.SaturdayAmIn, s.SaturdayAmOut, s.SaturdayPmIn, s.SaturdayPmOut) is { } saturday)
            return $"Saturdays: {saturday}";

        s.Name = s.Name.Trim();
        s.InCharge = s.InCharge.Trim();
        await _ready.Value;
        await _connection.InsertOrReplaceAsync(s);
        return null;
    }

    public Task CloseAsync() => _connection.CloseAsync();

    // Unlike a day in progress, official hours always need both ends.
    private static string? OfficialHoursProblem(int? amIn, int? amOut, int? pmIn, int? pmOut) =>
        amIn is null != amOut is null || pmIn is null != pmOut is null
            ? "Fill in both arrival and departure, or leave both blank."
            : DtrCalculator.Validate(amIn, amOut, pmIn, pmOut);
}
