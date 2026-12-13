using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

public class FixedRateRebateCalculatorTests
{
    private readonly FixedRateRebateCalculator _calculator = new();

    [Fact]
    public void Returns_price_times_percentage_times_volume_when_valid()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product { Price = 20m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var request = new CalculateRebateRequest { Volume = 5m };

        var success = _calculator.TryCalculate(rebate, product, request, out var amount);

        Assert.True(success);
        Assert.Equal(10m, amount);
    }

    [Fact]
    public void Fails_when_product_does_not_support_incentive()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product { Price = 20m, SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_calculator.TryCalculate(rebate, product, request, out _));
    }

    // Each row sets one of percentage, price or volume to zero.
    [Theory]
    [InlineData(0, 20, 5)]
    [InlineData(0.1, 0, 5)]
    [InlineData(0.1, 20, 0)]
    public void Fails_when_any_input_is_zero(decimal percentage, decimal price, decimal volume)
    {
        var rebate = new Rebate { Percentage = percentage };
        var product = new Product { Price = price, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var request = new CalculateRebateRequest { Volume = volume };

        Assert.False(_calculator.TryCalculate(rebate, product, request, out _));
    }
}
