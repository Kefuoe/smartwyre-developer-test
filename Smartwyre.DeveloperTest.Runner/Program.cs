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
        // 1️⃣ Setup dependency injection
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

        // 2️⃣ Resolve the RebateService
        var rebateService = serviceProvider.GetRequiredService<IRebateService>();

        // 3️⃣ Prompt for user input
        Console.WriteLine("Enter Rebate Identifier:");
        var rebateId = Console.ReadLine();

        Console.WriteLine("Enter Product Identifier:");
        var productId = Console.ReadLine();

        Console.WriteLine("Enter Volume:");
        var volumeInput = Console.ReadLine();
        decimal.TryParse(volumeInput, out var volume);

        // 4️⃣ Call the service
        var result = rebateService.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        });

        // 5️⃣ Display result
        Console.WriteLine(result.Success
            ? "✅ Rebate calculation succeeded!"
            : "❌ Rebate calculation failed.");
    }
}
