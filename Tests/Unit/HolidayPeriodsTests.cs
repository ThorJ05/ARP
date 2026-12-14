using BusinessEsbjerg.Holiday.Domain.Balances;
using BusinessEsbjerg.Holiday.Domain.Enums;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class HolidayPeriodsTests
{
    [Fact]
    public void Week6_available_from_1_May()
    {
        // Arrange
        var expires = new DateOnly(2028, 4, 30);

        // Act
        var from = HolidayPeriods.AvailableFrom(AccountType.Week6, expires);

        // Assert
        Assert.Equal(new DateOnly(2027, 5, 1), from);
    }
}
