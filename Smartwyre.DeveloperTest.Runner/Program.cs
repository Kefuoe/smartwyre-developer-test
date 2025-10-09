using System;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        // Setup dependency injection
        var services = new ServiceCollection();

        // Register Data Stores
        services.AddSingleton<IRebateDataStore, RebateDataStore>();
        services.AddSingleton<IProductDataStore, ProductDataStore>();

        // Register incentive calculators
        services.AddSingleton<IIncentiveCalculator, FixedCashAmountCalculator>();
        services.AddSingleton<IIncentiveCalculator, FixedRateRebateCalculator>();
        services.AddSingleton<IIncentiveCalculator, AmountPerUomCalculator>();

        // Register main RebateService
        services.AddSingleton<IRebateService, RebateService>();

        var serviceProvider = services.BuildServiceProvider();

        // Resolve the RebateService
        var rebateService = serviceProvider.GetRequiredService<IRebateService>();

        //  Prompt for user input
        Console.WriteLine("Enter Rebate Identifier:");
        var rebateId = Console.ReadLine();

        Console.WriteLine("Enter Product Identifier:");
        var productId = Console.ReadLine();

        Console.WriteLine("Enter Volume:");
        var volumeInput = Console.ReadLine();
        decimal.TryParse(volumeInput, out var volume);

        // Call the service
        var result = rebateService.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        });

        // 5️Display result
        if (result.Success)
        {
            Console.WriteLine("Rebate calculation succeeded!");
            Console.WriteLine($"Calculated Rebate Amount: {result.RebateAmount:C}");  // displays as currency
        }
        else
        {
            Console.WriteLine("Rebate calculation failed.");
        }
    }
}
