using BusinessEsbjerg.Holiday.Domain.Balances;
using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Enums;
using BusinessEsbjerg.Holiday.Domain.Requests;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class TransferRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 18);

    // hired 1 Sep 2025: the period 2025/26 has 184.68 hours that expire on 31 Dec 2026
    private static readonly Employee Anna = FullTimeEmployee(new DateOnly(2025, 9, 1));

    private static IReadOnlyList<string> Check(string periodDate, decimal hours,
        IReadOnlyList<TransferRequest>? others = null, bool enabled = true, DateOnly? today = null)
    {
        var day = today ?? Today;
        var rules = Rules(
            Rule(RuleKeys.TransferEnabled, enabled ? "true" : "false"),
            Rule(RuleKeys.TransferMaxDays, "5"),
            Rule(RuleKeys.TransferDeadlineWeek5, "12-31"),
            Rule(RuleKeys.TransferDeadlineWeek6, "09-30"));
        var accounts = Accounts(Anna);
        var entries = AccrualPlanner.Plan(Anna, accounts, [], rules, day);
        var transferRules = new TransferRules(Anna, accounts, entries, others ?? [], rules, day);

        return transferRules.Check(new NewTransferRequest(AccountType.Weeks1To5, DateOnly.Parse(periodDate), hours));
    }

    private static TransferRequest Earlier(string periodDate, decimal hours, RequestStatus status) => new()
    {
        AccountType = AccountType.Weeks1To5,
        FromPeriodStart = DateOnly.Parse(periodDate),
        Hours = hours,
        Status = status
    };

    [Fact]
    public void Max_5_days_per_period()
    {
        var approved = Earlier("2025-09-01", 37m, RequestStatus.Approved);

        var errors = Check("2025-09-01", 7.4m, [approved]);

        Assert.Contains("37.00 hours from this period are already", Assert.Single(errors));
    }
}
