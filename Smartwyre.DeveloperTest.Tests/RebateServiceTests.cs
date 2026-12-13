using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateDataStore = new();
    private readonly Mock<IProductDataStore> _productDataStore = new();

    private readonly IIncentiveCalculator[] _allCalculators =
    {
        new FixedCashAmountCalculator(),
        new FixedRateRebateCalculator(),
        new AmountPerUomCalculator()
    };

    private readonly CalculateRebateRequest _request = new()
    {
        RebateIdentifier = "R1",
        ProductIdentifier = "P1",
        Volume = 3m
    };

    private RebateService CreateService(params IIncentiveCalculator[] calculators) =>
        new(_rebateDataStore.Object, _productDataStore.Object, calculators);

    private void Setup(Rebate rebate, Product product)
    {
        _rebateDataStore.Setup(s => s.GetRebate("R1")).Returns(rebate);
        _productDataStore.Setup(s => s.GetProduct("P1")).Returns(product);
    }

    [Fact]
    public void Stores_result_when_calculation_succeeds()
    {
        var rebate = new Rebate { Incentive = IncentiveType.AmountPerUom, Amount = 2m };
        Setup(rebate, new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom });

        var result = CreateService(_allCalculators).Calculate(_request);

        Assert.True(result.Success);
        _rebateDataStore.Verify(s => s.StoreCalculationResult(rebate, 6m), Times.Once);
    }

    [Fact]
    public void Does_not_store_when_calculation_fails()
    {
        var rebate = new Rebate { Incentive = IncentiveType.AmountPerUom, Amount = 0m };
        Setup(rebate, new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom });

        var result = CreateService(_allCalculators).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.Verify(s => s.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Does_not_store_when_rebate_not_found()
    {
        Setup(null, new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom });

        var result = CreateService(_allCalculators).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.Verify(s => s.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Does_not_store_when_product_not_found()
    {
        Setup(new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 50m }, null);

        var result = CreateService(_allCalculators).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.Verify(s => s.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Does_not_store_when_no_calculator_matches_incentive()
    {
        Setup(
            new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 50m },
            new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount });

        var result = CreateService(new AmountPerUomCalculator()).Calculate(_request);

        Assert.False(result.Success);
        _rebateDataStore.Verify(s => s.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}
