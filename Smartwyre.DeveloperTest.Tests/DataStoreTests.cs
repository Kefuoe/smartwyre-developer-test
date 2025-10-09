using Xunit;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Tests
{
    public class DataStoreTests
    {
        [Fact]
        public void ProductDataStore_ShouldReturnProduct_WhenProductIdentifierExists()
        {
            // Arrange
            var store = new ProductDataStore();

            // Act
            var product = store.GetProduct("TestProduct");

            // Assert
            Assert.NotNull(product);
            Assert.IsType<Product>(product);
            Assert.False(string.IsNullOrEmpty(product.Identifier));
        }


        [Fact]
        public void RebateDataStore_ShouldReturnRebate_WhenRebateIdentifierExists()
        {
            // Arrange
            var store = new RebateDataStore();

            // Act
            var rebate = store.GetRebate("TestRebate");

            // Assert
            Assert.NotNull(rebate);
            Assert.IsType<Rebate>(rebate);
            Assert.False(string.IsNullOrEmpty(rebate.Identifier));
        }


        [Fact]
        public void RebateDataStore_ShouldStoreCalculationResultSuccessfully()
        {
            // Arrange
            var store = new RebateDataStore();
            var rebate = new Rebate { Identifier = "R1", Amount = 200m };

            // Act
            var exception = Record.Exception(() => store.StoreCalculationResult(rebate, 150m));

            // Assert
            Assert.Null(exception); // Means no exception was thrown
        }
    }
}
