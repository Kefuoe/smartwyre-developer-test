using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    //Uses strategy pattern to delegate the actual calculation to the correct calculator.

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

        var result = new CalculateRebateResult();

        if (rebate == null || product == null)
        {
            result.Success = false;
            return result;
        }

        var calculator = _calculators.FirstOrDefault(c => c.CanCalculate(rebate.Incentive));

        if (calculator == null)
        {
            result.Success = false;
            return result;
        }

        try
        {
            var rebateAmount = calculator.CalculateRebate(rebate, product, request);
            _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);
            result.Success = rebateAmount > 0;
            result.RebateAmount = rebateAmount;   // store the calculated amount
        }
        catch
        {
            result.Success = false;
            result.RebateAmount = 0; // ensure rebate amount is set to
        }

        return result;
    }
}
