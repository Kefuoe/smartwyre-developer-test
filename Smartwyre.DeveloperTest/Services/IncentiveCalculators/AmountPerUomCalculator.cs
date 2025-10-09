using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.IncentiveCalculators;

public class AmountPerUomCalculator : IIncentiveCalculator
{
    public bool CanCalculate(IncentiveType incentiveType) => incentiveType == IncentiveType.AmountPerUom;

    public decimal CalculateRebate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate?.Amount <= 0 || request.Volume <= 0) return 0;
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom)) return 0;
        return rebate.Amount * request.Volume;
    }
}