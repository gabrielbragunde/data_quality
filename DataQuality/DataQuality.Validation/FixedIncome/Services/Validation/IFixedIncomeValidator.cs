namespace DataQuality.Validation.FixedIncome.Services.Validation;

using DataQuality.Validation.FixedIncome.Models;

/// <summary>
/// Interface for validating fixed income positions against historical data.
/// </summary>
public interface IFixedIncomeValidator
{
    /// <summary>
    /// Validates a new fixed income position against historical data using Mahalanobis distance.
    /// </summary>
    /// <param name="newPosition">The new position to validate.</param>
    /// <param name="historicalData">Historical positions for comparison.</param>
    /// <param name="threshold">The Mahalanobis distance threshold for determining divergence. 
    /// Typical values range from 2.5 to 3.0 for outlier detection.</param>
    /// <returns>A validation result containing the analysis outcome.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="ArgumentException">Thrown when historical data is insufficient.</exception>
    ValidationResult Validate(
        FixedIncomePosition newPosition, 
        IEnumerable<FixedIncomePosition> historicalData, 
        double threshold = 3.0);
}
