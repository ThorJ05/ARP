using BusinessEsbjerg.Holiday.Domain.Balances;
using static BusinessEsbjerg.Holiday.Tests.Unit.TestData;

namespace BusinessEsbjerg.Holiday.Tests.Unit;

public class AccrualCalculatorTests
{
    [Fact]
    public void Full_time_month()
    {
        var employee = FullTimeEmployee(new DateOnly(2026, 1, 1));

        var accrual = AccrualCalculator.ForMonth(employee, new DateOnly(2026, 3, 1), Rules())!;

        Assert.Equal(15.39m, accrual.Weeks1To5Hours); // 2.08 days * 7.4 h
         
        Assert.Equal(3.08m, accrual.Week6Hours);
        Assert.Equal(new DateOnly(2026, 3, 31), accrual.EarnedOn);
    }

    [Fact]
    public void Part_time_month()
    {
        var employee = FullTimeEmployee(new DateOnly(2026, 1, 1));
        employee.WorkSchedule = [PartTime(employee.Id, employee.HireDate)];

        var accrual = AccrualCalculator.ForMonth(employee, new DateOnly(2026, 3, 1), Rules())!;

        Assert.Equal(15.60m, accrual.Weeks1To5Hours); // 2.08 days * 7.5 h
        Assert.Equal(1.87m, accrual.Week6Hours);      // 3.083 * 22.5 / 37
    }

    [Fact]
    public void Starts_mid_month()
    { 
        var employee = FullTimeEmployee(new DateOnly(2026, 4, 16)); // 15 of 30 days

        var accrual = AccrualCalculator.ForMonth(employee, new DateOnly(2026, 4, 1), Rules())!;
        
        Assert.Equal(7.70m, accrual.Weeks1To5Hours); // 2.08 * 15/30 * 7.4
        Assert.Equal(1.55m, accrual.Week6Hours);     // 0.103 * 15 calendar days
    }
}
