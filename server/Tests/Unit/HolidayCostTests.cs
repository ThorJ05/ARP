using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Requests;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class HolidayCostTests
{
    private readonly Employee _employee = FullTimeEmployee(new DateOnly(2026, 1, 1));

    private static decimal Cost(Employee employee, DateOnly start, DateOnly end, HashSet<DateOnly>? daysOff = null) =>
        HolidayDays.Between(employee, start, end, daysOff ?? []).Sum(d => d.Hours);

    [Fact]
    public void Short_day_costs_less()
    {
        var friday = new DateOnly(2026, 11, 20);
        var tuesday = new DateOnly(2026, 11, 17);

        Assert.Equal(7m, Cost(_employee, friday, friday));
        Assert.Equal(7.5m, Cost(_employee, tuesday, tuesday));
    }
}
