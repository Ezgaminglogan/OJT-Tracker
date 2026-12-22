using SQLite;

namespace OjtTracker.Core.Models;

/// <summary>The single settings row. Blank official hours mean no duty.</summary>
public class OjtSettings
{
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string Name { get; set; } = "";
    public string InCharge { get; set; } = "";
    public int RequiredHours { get; set; } = 486;

    /// <summary>Times count to the nearest 1, 15 or 30 minutes.</summary>
    public int MinuteStep { get; set; } = 1;

    public int? RegularAmIn { get; set; } = 8 * 60;
    public int? RegularAmOut { get; set; } = 12 * 60;
    public int? RegularPmIn { get; set; } = 13 * 60;
    public int? RegularPmOut { get; set; } = 17 * 60;

    public int? SaturdayAmIn { get; set; }
    public int? SaturdayAmOut { get; set; }
    public int? SaturdayPmIn { get; set; }
    public int? SaturdayPmOut { get; set; }
}
