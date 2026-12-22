using System.Globalization;

namespace OjtTracker.Core.Time;

public static class TimeText
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    /// <summary>12-hour time without AM/PM, as written on Form 48.</summary>
    public static string Clock(int? minutes) => minutes is { } m ? At(m).ToString("h:mm", Culture) : "";

    public static string ClockWithPeriod(int minutes) => At(minutes).ToString("h:mm tt", Culture);

    public static string Duration(int minutes)
    {
        var (hours, rest) = Math.DivRem(minutes, 60);
        var hourText = string.Create(Culture, $"{hours:N0}h");
        return rest == 0 ? hourText : hours == 0 ? $"{rest}m" : $"{hourText} {rest}m";
    }

    /// <summary>The 24-hour value an HTML time input expects.</summary>
    public static string ToInput(int? minutes) => minutes is { } m ? At(m).ToString("HH:mm", Culture) : "";

    public static int? FromInput(string? value) =>
        TimeOnly.TryParse(value, Culture, out var time) ? time.Hour * 60 + time.Minute : null;

    private static TimeOnly At(int minutes) => new(minutes / 60 % 24, minutes % 60);
}
