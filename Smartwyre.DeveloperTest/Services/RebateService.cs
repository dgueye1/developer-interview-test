using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IEnumerable<IIncentiveCalculator> _calculators;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IIncentiveCalculator> calculators)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _calculators = calculators;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        // A missing rebate or product is a failed calculation, not a crash.
        if (rebate == null || product == null)
        {
            return new CalculateRebateResult { Success = false };
        }

        var calculator = _calculators.FirstOrDefault(c => c.Incentive == rebate.Incentive);

        if (calculator == null || !calculator.TryCalculate(rebate, product, request, out var rebateAmount))
        {
            return new CalculateRebateResult { Success = false };
        }

        _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);
        return new CalculateRebateResult { Success = true };
    }
}
