using SQLite;

namespace OjtTracker.Core.Models;

/// <summary>One row of the time record. Times are minutes since midnight.</summary>
public class DayRecord
{
    /// <summary>ISO date (yyyy-MM-dd), so text order is date order.</summary>
    [PrimaryKey]
    public string Date { get; set; } = "";

    public int? AmIn { get; set; }
    public int? AmOut { get; set; }
    public int? PmIn { get; set; }
    public int? PmOut { get; set; }
    public string Note { get; set; } = "";

    [Ignore]
    public bool HasTimes => (AmIn ?? AmOut ?? PmIn ?? PmOut) is not null;
}
