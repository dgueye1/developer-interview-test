using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Calculators;

public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator = new();

    [Fact]
    public void Returns_amount_times_volume_when_valid()
    {
        var rebate = new Rebate { Amount = 2m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = 3m };

        var success = _calculator.TryCalculate(rebate, product, request, out var amount);

        Assert.True(success);
        Assert.Equal(6m, amount);
    }

    [Fact]
    public void Fails_when_product_does_not_support_incentive()
    {
        var rebate = new Rebate { Amount = 2m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var request = new CalculateRebateRequest { Volume = 3m };

        Assert.False(_calculator.TryCalculate(rebate, product, request, out _));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(2, 0)]
    public void Fails_when_amount_or_volume_is_zero(decimal rebateAmount, decimal volume)
    {
        var rebate = new Rebate { Amount = rebateAmount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = volume };

        Assert.False(_calculator.TryCalculate(rebate, product, request, out _));
    }
}
