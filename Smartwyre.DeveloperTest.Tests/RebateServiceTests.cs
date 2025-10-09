using System.Collections.Generic;
using Moq;
using Xunit;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;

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

        // --------------------------------------------------------------------
        // Additional Comprehensive Unit Tests
        // --------------------------------------------------------------------

        [Fact]
        public void Calculate_ShouldReturnFailure_WhenRebateNotFound()
        {
            var rebateStoreMock = new Mock<IRebateDataStore>();
            var productStoreMock = new Mock<IProductDataStore>();
            var calculatorMock = new Mock<IIncentiveCalculator>();

            rebateStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns((Rebate)null);

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, new List<IIncentiveCalculator> { calculatorMock.Object });

            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "invalid", ProductIdentifier = "P1", Volume = 10 });

            Assert.False(result.Success);
            rebateStoreMock.Verify(r => r.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public void Calculate_ShouldReturnFailure_WhenProductNotFound()
        {
            var rebateStoreMock = new Mock<IRebateDataStore>();
            var productStoreMock = new Mock<IProductDataStore>();
            var calculatorMock = new Mock<IIncentiveCalculator>();

            rebateStoreMock.Setup(r => r.GetRebate("R1")).Returns(new Rebate());
            productStoreMock.Setup(p => p.GetProduct("invalid")).Returns((Product)null);

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, new List<IIncentiveCalculator> { calculatorMock.Object });

            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "invalid", Volume = 5 });

            Assert.False(result.Success);
        }

        [Fact]
        public void Calculate_ShouldReturnFailure_WhenNoCalculatorCanHandleIncentive()
        {
            var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
            var product = new Product();

            var rebateStoreMock = new Mock<IRebateDataStore>();
            var productStoreMock = new Mock<IProductDataStore>();
            var calculatorMock = new Mock<IIncentiveCalculator>();

            rebateStoreMock.Setup(r => r.GetRebate("R1")).Returns(rebate);
            productStoreMock.Setup(p => p.GetProduct("P1")).Returns(product);
            calculatorMock.Setup(c => c.CanCalculate(It.IsAny<IncentiveType>())).Returns(false);

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, new List<IIncentiveCalculator> { calculatorMock.Object });

            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 });

            Assert.False(result.Success);
        }

        [Fact]
        public void Calculate_ShouldSucceed_WhenValidInputsAndCalculatorReturnsPositiveAmount()
        {
            var rebate = new Rebate { Incentive = IncentiveType.FixedRateRebate };
            var product = new Product();

            var rebateStoreMock = new Mock<IRebateDataStore>();
            var productStoreMock = new Mock<IProductDataStore>();
            var calculatorMock = new Mock<IIncentiveCalculator>();

            rebateStoreMock.Setup(r => r.GetRebate("R1")).Returns(rebate);
            productStoreMock.Setup(p => p.GetProduct("P1")).Returns(product);
            calculatorMock.Setup(c => c.CanCalculate(rebate.Incentive)).Returns(true);
            calculatorMock.Setup(c => c.CalculateRebate(rebate, product, It.IsAny<CalculateRebateRequest>())).Returns(50m);

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, new List<IIncentiveCalculator> { calculatorMock.Object });

            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 });

            Assert.True(result.Success);
            Assert.Equal(50m, result.RebateAmount);
            rebateStoreMock.Verify(r => r.StoreCalculationResult(rebate, 50m), Times.Once);
        }

        [Fact]
        public void Calculate_ShouldFail_WhenCalculatorThrowsException()
        {
            var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
            var product = new Product();

            var rebateStoreMock = new Mock<IRebateDataStore>();
            var productStoreMock = new Mock<IProductDataStore>();
            var calculatorMock = new Mock<IIncentiveCalculator>();

            rebateStoreMock.Setup(r => r.GetRebate("R1")).Returns(rebate);
            productStoreMock.Setup(p => p.GetProduct("P1")).Returns(product);
            calculatorMock.Setup(c => c.CanCalculate(It.IsAny<IncentiveType>())).Returns(true);
            calculatorMock.Setup(c => c.CalculateRebate(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()))
                          .Throws(new System.Exception("Test exception"));

            var service = new RebateService(rebateStoreMock.Object, productStoreMock.Object, new List<IIncentiveCalculator> { calculatorMock.Object });

            var result = service.Calculate(new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 });

            Assert.False(result.Success);
            Assert.Equal(0, result.RebateAmount);
        }
    }
}
