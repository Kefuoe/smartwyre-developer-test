using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    public Product GetProduct(string productIdentifier)
    {
        return new Product
        {
            Identifier = productIdentifier,
            Price = 50m,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };
    }
}
