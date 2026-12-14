using BusinessEsbjerg.Holiday.Domain.Calendar;
using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Enums;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class CompanyDayOffRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateOnly TripDay = new(2027, 5, 7); // a Friday, not a public holiday

    // holiday Monday 3 to Friday 7 May 2027
    private static HolidayRequest Holiday(RequestStatus status) => new()
    {
        Status = status,
        AccountType = AccountType.Weeks1To5,
        StartDate = new DateOnly(2027, 5, 3),
        EndDate = new DateOnly(2027, 5, 7)
    };

    private static IReadOnlyList<string> Add(DateOnly date, params HolidayRequest[] holidays) =>
        CompanyDayOffRules.CheckAdd(date, "Company trip", Today, [], holidays);

    [Fact]
    public void Past_date_rejected()
    {
        Assert.Contains(Add(Today), e => e.Contains("after today"));
    }

    [Fact]
    public void Cant_remove_inside_holiday()
    {
        var day = new CompanyDayOff { Date = TripDay, Name = "Trip" };

        var errors = CompanyDayOffRules.CheckRemove(day, Today, [Holiday(RequestStatus.Approved)]);

        Assert.Contains(errors, e => e.Contains("holiday covers that date"));
    }
}
