# Smartwyre Developer Test Instructions

You have been selected to complete our candidate coding exercise. Please follow the directions in this readme.

Clone, **DO NOT FORK**, this repository to your account on the online Git resource of your choosing (GitHub, BitBucket, GitLab, etc.). Your solution should retain previous commit history and you should utilize best practices for committing your changes to the repository.

You are welcome to use whatever tools you normally would when coding — including documentation, libraries, frameworks, or AI tools (such as ChatGPT or Copilot).

However, it is important that you fully understand your solution. As part of the interview process, we will review your code with you in detail. You should be able to:

- Explain the design choices you made.
- Walk us through how your solution works.
- Make modifications or extensions to your code during the review.

Please note: if your submission appears to have been generated entirely by an AI agent or another third party, without your own understanding or contribution, it will not meet our evaluation criteria.

# The Exercise

In the 'RebateService.cs' file you will find a method for calculating a rebate. At a high level the steps for calculating a rebate are:

 1. Lookup the rebate that the request is being made against.
 2. Lookup the product that the request is being made against.
 2. Check that the rebate and request are valid to calculate the incentive type rebate.
 3. Store the rebate calculation.

What we'd like you to do is refactor the code with the following things in mind:

 - Adherence to SOLID principles
 - Testability
 - Readability
 - Currently there are 3 known incentive types. In the future the business will want to add many more incentive types. Your solution should make it easy for developers to add new incentive types in the future.

We’d also like you to 
 - Add some unit tests to the Smartwyre.DeveloperTest.Tests project to show how you would test the code that you’ve produced 
 - Run the RebateService from the Smartwyre.DeveloperTest.Runner console application accepting inputs (either via command line arguments or via prompts is fine)

The only specific "rules" are:

- The solution must build
- All tests must pass

You are free to use any frameworks/NuGet packages that you see fit. You should plan to spend around 1 hour completing the exercise.

Feel free to use code comments to describe your changes. You are also welcome to update this readme with any important details for us to consider.

Once you have completed the exercise either ensure your repository is available publicly or contact the hiring manager to set up a private share.

# My changes

## Design

- `RebateService` now does only the four steps: look up the rebate, look up the product, calculate, and store the result if it worked.
- Its dependencies are passed into the constructor as interfaces: `IRebateDataStore`, `IProductDataStore` and a collection of `IIncentiveCalculator`. Nothing is created with `new` inside the service, so it can be unit tested with fakes.
- Each incentive type has its own small calculator class in `Services/Calculators`. It holds that type's validation rules and formula. The service picks the calculator whose `Incentive` matches the rebate's incentive type.
- `Smartwyre.DeveloperTest.Runner/Program.cs` is the only place that creates the concrete classes and wires them together.

## Adding a new incentive type

1. Add the value to `IncentiveType` and `SupportedIncentiveType`.
2. Add one class that implements `IIncentiveCalculator`.
3. Add an instance of it to the calculator list in `Program.cs`.

`RebateService` does not change.

## Behaviour

The rules and formulas are the same as before. One difference: a missing rebate or product now returns `Success = false`. The old code threw a `NullReferenceException` in that case, because it read `rebate.Incentive` before its null check and never checked `product` for `FixedCashAmount`. An unknown incentive type still returns `Success = false`.

## Running

```
dotnet build
dotnet test
dotnet run --project Smartwyre.DeveloperTest.Runner
```

The runner asks for a rebate identifier, a product identifier and a volume. The data stores are still the original stubs and return empty objects, so the runner reports that the rebate could not be calculated until a real database is wired in.

## Tests

- `Calculators/*Tests.cs` cover the success case and each failure rule for every incentive type.
- `RebateServiceTests` uses Moq to check that the result is stored only when the calculation succeeds. It also covers a missing rebate, a missing product and an incentive type with no calculator.
