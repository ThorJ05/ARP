using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Rules;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class RuleChangeTests
{
    private static readonly DateOnly Today = new(2026, 11, 23);

    private static List<RuleParameter> Existing(string key, string value) => [Rule(key, value)];

    [Fact]
    public void Past_date_rejected()
    {
        var existing = Existing(RuleKeys.Weeks1To5DaysPerMonth, "2.08");

        Assert.NotEmpty(RuleChange.Check(existing, "2.16", Today, Today));
        Assert.NotEmpty(RuleChange.Check(existing, "2.16", new DateOnly(2025, 1, 1), Today));
    }
}
