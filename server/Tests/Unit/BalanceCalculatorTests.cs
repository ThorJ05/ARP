using BusinessEsbjerg.Holiday.Domain.Balances;
using BusinessEsbjerg.Holiday.Domain.Enums;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class BalanceCalculatorTests
{
    private static readonly DateOnly Expires2026 = new(2026, 12, 31);
    private static readonly DateOnly Expires2027 = new(2027, 12, 31);

    [Fact]
    public void Uses_oldest_hours_first()
    {
        var entries = new[]
        {
            Entry(20m, new DateOnly(2026, 8, 31), Expires2026),
            Entry(10m, new DateOnly(2026, 9, 30), Expires2027),
            Entry(-25m, new DateOnly(2026, 10, 5), type: LedgerEntryType.Usage)
        };

        var balance = BalanceCalculator.Calculate(AccountType.Weeks1To5, entries, new DateOnly(2026, 10, 5));

        var bucket = Assert.Single(balance.Buckets);
        Assert.Equal(Expires2027, bucket.ExpiresOn);
        Assert.Equal(5m, bucket.Hours);
        Assert.Equal(5m, balance.TotalHours);
    }

    [Fact]
    public void Unused_hours_expire()
    {
        var entries = new[] { Entry(10m, new DateOnly(2026, 8, 31), Expires2026) };

        var balance = BalanceCalculator.Calculate(AccountType.Weeks1To5, entries, new DateOnly(2027, 1, 5));

        Assert.Equal(0m, balance.TotalHours);
        Assert.Equal(10m, balance.ExpiredHours);
    }

    [Fact]
    public void Overuse_gives_debt()
    {
        var entries = new[]
        {
            Entry(10m, new DateOnly(2026, 9, 30), Expires2027),
            Entry(-15m, new DateOnly(2026, 10, 5), type: LedgerEntryType.Usage)
        };

        var balance = BalanceCalculator.Calculate(AccountType.Weeks1To5, entries, new DateOnly(2026, 10, 5));

        Assert.Equal(-5m, balance.TotalHours);
    }
}
