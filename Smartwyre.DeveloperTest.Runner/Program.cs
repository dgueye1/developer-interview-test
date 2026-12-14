using System;
using System.Globalization;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        // The only place that knows the concrete classes. Register new incentive calculators here.
        var rebateService = new RebateService(
            new RebateDataStore(),
            new ProductDataStore(),
            new IIncentiveCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator()
            });

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = Prompt("Rebate identifier: "),
            ProductIdentifier = Prompt("Product identifier: "),
            Volume = PromptDecimal("Volume: ")
        };

        var result = rebateService.Calculate(request);

        Console.WriteLine(result.Success
            ? "Rebate calculated and stored."
            : "Rebate could not be calculated for this rebate and product.");
    }

    private static string Prompt(string label)
    {
        Console.Write(label);
        return Console.ReadLine()?.Trim() ?? throw new InvalidOperationException("No input available.");
    }

    private static decimal PromptDecimal(string label)
    {
        while (true)
        {
            if (decimal.TryParse(Prompt(label), NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("Please enter a number, for example 10 or 2.5.");
        }
    }
}
