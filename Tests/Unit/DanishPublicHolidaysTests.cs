using BusinessEsbjerg.Holiday.Domain.Calendar;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class DanishPublicHolidaysTests
{
    [Fact]
    public void Holidays_follow_Easter()
    {
        var holidays = DanishPublicHolidays.In(2026);

        Assert.Contains(new DateOnly(2026, 4, 2), holidays);  // Maundy Thursday
        Assert.Contains(new DateOnly(2026, 5, 14), holidays); // Ascension Day
        Assert.Contains(new DateOnly(2026, 5, 25), holidays); // Whit Monday
        Assert.Contains(new DateOnly(2026, 12, 26), holidays);
        Assert.Equal(10, holidays.Count);
    }
}
