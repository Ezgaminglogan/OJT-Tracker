using System.Globalization;
using OjtTracker.Core.Models;

namespace OjtTracker.Core.Time;

public static class DtrCalculator
{
    private const int Noon = 12 * 60;

    /// <summary>A copy of the day with its times moved to the nearest step, as they count on Form 48.</summary>
    public static DayRecord Counted(DayRecord day, int step)
    {
        int? Nearest(int? time) => (time + step / 2) / step * step;
        return new()
        {
            Date = day.Date,
            Note = day.Note,
            AmIn = Nearest(day.AmIn),
            AmOut = Nearest(day.AmOut),
            PmIn = Nearest(day.PmIn),
            PmOut = Nearest(day.PmOut),
        };
    }

    /// <summary>Minutes actually worked, from each arrival to its departure.</summary>
    public static int Rendered(DayRecord day) =>
        Length(day.AmIn, day.AmOut) + Length(day.PmIn, day.PmOut);

    /// <summary>Official minutes not worked, or null while that cannot be known yet.</summary>
    public static int? Undertime(DayRecord day, OjtSettings settings, DateOnly today)
    {
        var date = DateOnly.ParseExact(day.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var openSession = day.AmIn is null != day.AmOut is null || day.PmIn is null != day.PmOut is null;
        if (!day.HasTimes || openSession || (date >= today && day.PmOut is null))
            return null;

        var (amIn, amOut, pmIn, pmOut) = date.DayOfWeek switch
        {
            DayOfWeek.Sunday => (null, null, null, null),
            DayOfWeek.Saturday => (settings.SaturdayAmIn, settings.SaturdayAmOut, settings.SaturdayPmIn, settings.SaturdayPmOut),
            _ => (settings.RegularAmIn, settings.RegularAmOut, settings.RegularPmIn, settings.RegularPmOut),
        };

        return Length(amIn, amOut) + Length(pmIn, pmOut)
            - Overlap(amIn, amOut, day.AmIn, day.AmOut) - Overlap(amIn, amOut, day.PmIn, day.PmOut)
            - Overlap(pmIn, pmOut, day.AmIn, day.AmOut) - Overlap(pmIn, pmOut, day.PmIn, day.PmOut);
    }

    /// <summary>The column the next time in or out belongs to, or null when the day is complete.</summary>
    public static Punch? NextPunch(DayRecord day, int now) => day switch
    {
        { PmOut: not null } => null,
        { PmIn: not null } => Punch.PmOut,
        { AmOut: not null } => Punch.PmIn,
        { AmIn: not null } => Punch.AmOut,
        _ => now < Noon ? Punch.AmIn : Punch.PmIn,
    };

    public static void Apply(DayRecord day, Punch punch, int? time)
    {
        switch (punch)
        {
            case Punch.AmIn: day.AmIn = time; break;
            case Punch.AmOut: day.AmOut = time; break;
            case Punch.PmIn: day.PmIn = time; break;
            case Punch.PmOut: day.PmOut = time; break;
        }
    }

    /// <summary>What is wrong with a set of times, or null when they are fine.</summary>
    public static string? Validate(int? amIn, int? amOut, int? pmIn, int? pmOut)
    {
        if (amIn is null && amOut is not null) return "Add the morning arrival, or clear the morning departure.";
        if (pmIn is null && pmOut is not null) return "Add the afternoon arrival, or clear the afternoon departure.";
        if (amIn is not null && amOut is null && pmIn is not null) return "Add the morning departure before the afternoon.";
        if (amOut <= amIn) return "The morning departure must be later than the arrival.";
        if (pmOut <= pmIn) return "The afternoon departure must be later than the arrival.";
        if (pmIn < amOut) return "The afternoon can't start before the morning ends.";
        return null;
    }

    private static int Length(int? start, int? end) => Math.Max(0, end - start ?? 0);

    private static int Overlap(int? startA, int? endA, int? startB, int? endB) =>
        startA is null || endA is null || startB is null || endB is null
            ? 0
            : Length(Math.Max(startA.Value, startB.Value), Math.Min(endA.Value, endB.Value));
}
