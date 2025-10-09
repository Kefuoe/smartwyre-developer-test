
using Xunit;
using Moq;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;
using System.Collections.Generic;



namespace Smartwyre.DeveloperTest.Tests
{
    public class RebateServiceTests
    {
        [Fact]
        public void Calculate_ShouldReturnSuccess_WhenFixedCashAmountIsValid()
        {
            // Arrange
            var rebate = new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedCashAmount, Amount = 100m };
            var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

            var rebateStoreMock = new Mock<IRebateDataStore>();
            rebateStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);

            var productStoreMock = new Mock<IProductDataStore>();
            productStoreMock.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(product);

            var calculators = new List<IIncentiveCalculator> { new FixedCashAmountCalculator() };

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, calculators);

            // Act
            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 });

            // Assert
            Assert.True(result.Success);
            rebateStoreMock.Verify(r => r.StoreCalculationResult(rebate, 100m), Times.Once);
        }
    }
}
