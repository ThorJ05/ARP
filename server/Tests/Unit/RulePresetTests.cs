using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Rules;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class RulePresetTests
{
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateOnly NextYear = new(2027, 1, 1);

    // Business Esbjerg's values today (the KL 05.11 model)
    private static List<RuleParameter> CurrentRules() =>
    [
        Rule(RuleKeys.Weeks1To5DaysPerMonth, "2.08"),
        Rule(RuleKeys.Week6Enabled, "true"),
        Rule(RuleKeys.Week6HoursPerMonth, "3.083")
    ];

    [Fact]
    public void Presets_are_valid()
    {
        foreach (var preset in RulePresets.All)
            Assert.Empty(RulePresets.Check(preset, CurrentRules(), NextYear, Today));
    }
}
