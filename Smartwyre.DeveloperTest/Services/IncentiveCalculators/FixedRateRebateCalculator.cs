using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

public class FixedRateRebateCalculator : IIncentiveCalculator
{
    public bool CanCalculate(IncentiveType incentiveType) => incentiveType == IncentiveType.FixedRateRebate;

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate?.Percentage <= 0 || product?.Price <= 0 || request.Volume <= 0) return 0;
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate)) return 0;
        return product.Price * rebate.Percentage * request.Volume;
    }
}