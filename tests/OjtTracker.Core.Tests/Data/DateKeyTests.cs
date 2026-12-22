using System.Globalization;
using OjtTracker.Core.Data;
using OjtTracker.Core.Models;
using OjtTracker.Core.Time;

namespace OjtTracker.Core.Tests.Data;

public class DateKeyTests
{
    [Fact]
    public void Dates_do_not_depend_on_the_phone_calendar()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("th-TH"); // Buddhist calendar
            var date = new DateOnly(2026, 12, 21);
            Assert.Equal("2026-12-21", OjtDatabase.Key(date));

            var day = new DayRecord { Date = "2026-12-21", AmIn = 480, AmOut = 720, PmIn = 780, PmOut = 990 };
            Assert.Equal(30, DtrCalculator.Undertime(day, new OjtSettings(), date));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
