using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    [Fact]
    public void Returns_rebate_amount_when_valid()
    {
        var rebate = new Rebate { Amount = 50m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        var success = _calculator.TryCalculate(rebate, product, new CalculateRebateRequest(), out var amount);

        Assert.True(success);
        Assert.Equal(50m, amount);
    }

    [Fact]
    public void Fails_when_product_does_not_support_incentive()
    {
        var rebate = new Rebate { Amount = 50m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };

        Assert.False(_calculator.TryCalculate(rebate, product, new CalculateRebateRequest(), out _));
    }

    [Fact]
    public void Fails_when_rebate_amount_is_zero()
    {
        var rebate = new Rebate { Amount = 0m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        Assert.False(_calculator.TryCalculate(rebate, product, new CalculateRebateRequest(), out _));
    }
}
