using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Calculators;

// One implementation per incentive type. To add a new type, add a class that implements this
// and register it where RebateService is created; RebateService itself does not change.
public interface IIncentiveCalculator
{
    IncentiveType Incentive { get; }

    // Returns false when the rebate, product or request are not valid for this incentive type.
    bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount);
}
