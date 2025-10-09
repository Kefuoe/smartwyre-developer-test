using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

public class FixedCashAmountCalculator : IIncentiveCalculator
{
    public bool CanCalculate(IncentiveType incentiveType) => incentiveType == IncentiveType.FixedCashAmount;

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate?.Amount <= 0) return 0;
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount)) return 0;
        return rebate.Amount;
    }
}