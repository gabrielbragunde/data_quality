# Fixed Income Validation - Usage Example

This document demonstrates how to use the Fixed Income Validation system.

## Basic Usage

```csharp
using DataQuality.Validation.FixedIncome.Models;
using DataQuality.Validation.FixedIncome.Services.Statistics;
using DataQuality.Validation.FixedIncome.Services.Validation;

// 1. Create the calculator and validator
var calculator = new MahalanobisCalculator();
var validator = new FixedIncomeValidator(calculator);

// 2. Prepare historical data (minimum 2 records)
var historicalData = new List<FixedIncomePosition>
{
    new() 
    { 
        MarketPrice = 1000.50m, 
        CurvePrice = 1001.00m, 
        MaturityDate = new DateTime(2025, 12, 31),
        PositionDate = DateTime.Today
    },
    new() 
    { 
        MarketPrice = 1002.30m, 
        CurvePrice = 1003.20m, 
        MaturityDate = new DateTime(2025, 12, 30),
        PositionDate = DateTime.Today
    },
    new() 
    { 
        MarketPrice = 999.80m, 
        CurvePrice = 1000.50m, 
        MaturityDate = new DateTime(2026, 01, 05),
        PositionDate = DateTime.Today
    },
    new() 
    { 
        MarketPrice = 1001.20m, 
        CurvePrice = 1002.10m, 
        MaturityDate = new DateTime(2025, 12, 28),
        PositionDate = DateTime.Today
    }
};

// 3. Create new position to validate
var newPosition = new FixedIncomePosition
{
    Id = "POS-12345",
    ClientId = "CLIENT-001",
    SecurityId = "SEC-ABC",
    MarketPrice = 1000.90m,
    CurvePrice = 1001.50m,
    MaturityDate = new DateTime(2025, 12, 29),
    PositionDate = DateTime.Today
};

// 4. Perform validation with threshold (default is 3.0)
var result = validator.Validate(newPosition, historicalData, threshold: 3.0);

// 5. Check results
if (result.HasDivergence)
{
    Console.WriteLine($"⚠️ DIVERGENCE DETECTED!");
    Console.WriteLine($"Message: {result.Message}");
    Console.WriteLine($"Mahalanobis Distance: {result.MahalanobisDistance:F2}");
    Console.WriteLine($"Threshold: {result.Threshold:F2}");
}
else
{
    Console.WriteLine($"✅ NO DIVERGENCE");
    Console.WriteLine($"Message: {result.Message}");
    Console.WriteLine($"Mahalanobis Distance: {result.MahalanobisDistance:F2}");
}

Console.WriteLine($"Historical records used: {result.HistoricalRecordCount}");
```

## Understanding the Threshold

The `threshold` parameter determines how sensitive the validation is:

- **Threshold = 2.5**: More sensitive, will flag more positions as outliers
- **Threshold = 3.0**: Balanced approach (recommended default)
- **Threshold = 3.5**: Less sensitive, only extreme outliers are flagged

## What is Mahalanobis Distance?

The Mahalanobis distance is a measure of how many standard deviations away a point is from the mean of a distribution, taking into account the correlations between variables.

In this implementation, we analyze three variables:
1. **Market Price** - The market price of the security
2. **Curve Price** - The theoretical curve price
3. **Days to Maturity** - Days remaining until the security matures

## Dependency Injection Example

For use with DI containers (e.g., Microsoft.Extensions.DependencyInjection):

```csharp
services.AddScoped<IMahalanobisCalculator, MahalanobisCalculator>();
services.AddScoped<IFixedIncomeValidator, FixedIncomeValidator>();
```

## Error Handling

The validator handles edge cases gracefully:

- **Insufficient historical data**: Requires at least 2 historical records
- **Null parameters**: Throws `ArgumentNullException`
- **Singular covariance matrix**: Returns result with `HasDivergence = true` and error message
