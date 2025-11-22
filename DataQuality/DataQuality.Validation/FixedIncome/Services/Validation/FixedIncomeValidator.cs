namespace DataQuality.Validation.FixedIncome.Services.Validation;

using DataQuality.Validation.FixedIncome.Helpers;
using DataQuality.Validation.FixedIncome.Models;
using DataQuality.Validation.FixedIncome.Services.Statistics;

/// <summary>
/// Implementation of fixed income position validator using Mahalanobis distance.
/// Follows Single Responsibility Principle - only handles validation orchestration.
/// </summary>
public class FixedIncomeValidator : IFixedIncomeValidator
{
    private readonly IMahalanobisCalculator _mahalanobisCalculator;

    /// <summary>
    /// Initializes a new instance of the FixedIncomeValidator class.
    /// </summary>
    /// <param name="mahalanobisCalculator">The calculator for Mahalanobis distance.</param>
    public FixedIncomeValidator(IMahalanobisCalculator mahalanobisCalculator)
    {
        _mahalanobisCalculator = mahalanobisCalculator ?? throw new ArgumentNullException(nameof(mahalanobisCalculator));
    }

    /// <summary>
    /// Validates a new fixed income position against historical data using Mahalanobis distance.
    /// </summary>
    /// <param name="newPosition">The new position to validate.</param>
    /// <param name="historicalData">Historical positions for comparison.</param>
    /// <param name="threshold">The Mahalanobis distance threshold for determining divergence.</param>
    /// <returns>A validation result containing the analysis outcome.</returns>
    public ValidationResult Validate(
        FixedIncomePosition newPosition, 
        IEnumerable<FixedIncomePosition> historicalData, 
        double threshold = 3.0)
    {
        if (newPosition == null)
            throw new ArgumentNullException(nameof(newPosition));

        if (historicalData == null)
            throw new ArgumentNullException(nameof(historicalData));

        var historicalList = historicalData.ToList();

        if (historicalList.Count < 2)
            throw new ArgumentException("Historical data must contain at least 2 positions for statistical analysis.", nameof(historicalData));

        // Determine reference date for maturity calculations
        var referenceDate = newPosition.PositionDate ?? DateTime.Today;

        // Convert positions to numerical vectors
        var newVector = PositionConverter.ToVector(newPosition, referenceDate);
        var historicalMatrix = PositionConverter.ToMatrix(historicalList, referenceDate);

        // Calculate Mahalanobis distance
        double mahalanobisDistance;
        try
        {
            mahalanobisDistance = _mahalanobisCalculator.Calculate(newVector, historicalMatrix);
        }
        catch (Exception ex)
        {
            return new ValidationResult
            {
                NewPosition = newPosition,
                HasDivergence = true,
                MahalanobisDistance = double.NaN,
                Threshold = threshold,
                HistoricalRecordCount = historicalList.Count,
                Message = $"Failed to calculate Mahalanobis distance: {ex.Message}"
            };
        }

        // Determine if there's a divergence
        var hasDivergence = mahalanobisDistance > threshold;

        // Build result message
        var message = hasDivergence
            ? $"Divergence detected. Mahalanobis distance ({mahalanobisDistance:F2}) exceeds threshold ({threshold:F2})."
            : $"No divergence detected. Mahalanobis distance ({mahalanobisDistance:F2}) is within acceptable range (threshold: {threshold:F2}).";

        return new ValidationResult
        {
            NewPosition = newPosition,
            HasDivergence = hasDivergence,
            MahalanobisDistance = mahalanobisDistance,
            Threshold = threshold,
            HistoricalRecordCount = historicalList.Count,
            Message = message
        };
    }
}
