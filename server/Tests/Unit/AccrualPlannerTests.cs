using BusinessEsbjerg.Holiday.Domain.Balances;
using BusinessEsbjerg.Holiday.Domain.Enums;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class AccrualPlannerTests
{
    [Fact]
    public void Running_twice_adds_nothing()
    {
        var employee = FullTimeEmployee(new DateOnly(2026, 1, 1));
        var accounts = Accounts(employee);
        var until = new DateOnly(2026, 6, 30);
        var first = AccrualPlanner.Plan(employee, accounts, [], Rules(), until);

        var second = AccrualPlanner.Plan(employee, accounts, first, Rules(), until);

        Assert.Empty(second);
    }

    [Fact]
    public void Schedule_change_keeps_days()
    {
        var employee = FullTimeEmployee(new DateOnly(2026, 1, 1));
        employee.WorkSchedule.Add(PartTime(employee.Id, new DateOnly(2026, 7, 1)));
        var accounts = Accounts(employee);
        
        var weeks1To5 = accounts.Single(a => a.Type == AccountType.Weeks1To5);

        var entries = AccrualPlanner.Plan(employee, accounts, [], Rules(), new DateOnly(2026, 7, 1));
        var conversion = entries.Single(e => e.AccountId == weeks1To5.Id && e.Type == LedgerEntryType.ScheduleConversion);
        var balance = BalanceCalculator.Calculate(AccountType.Weeks1To5,
            entries.Where(e => e.AccountId == weeks1To5.Id), new DateOnly(2026, 7, 1));

        // 6 months * 15.39 = 92.34 h = 12.48 days at 7.4 h, which is 93.59 h at 7.5 h
        Assert.Equal(1.25m, conversion.Hours);
        Assert.Equal(93.59m, balance.TotalHours);
        Assert.Equal(Math.Round(92.34m / 7.4m, 2), Math.Round(balance.TotalHours / 7.5m, 2));
    }
}
