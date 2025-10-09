using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

public interface IIncentiveCalculator
{
    bool CanCalculate(IncentiveType incentiveType);
    decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request);
}
