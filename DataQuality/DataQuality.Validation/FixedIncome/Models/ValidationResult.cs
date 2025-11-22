namespace DataQuality.Validation.FixedIncome.Models;

/// <summary>
/// Represents the result of a fixed income position validation.
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// The new position that was validated.
    /// </summary>
    public required FixedIncomePosition NewPosition { get; init; }

    /// <summary>
    /// Indicates whether a divergence was detected.
    /// </summary>
    public bool HasDivergence { get; init; }

    /// <summary>
    /// The calculated Mahalanobis distance for the new position.
    /// </summary>
    public double MahalanobisDistance { get; init; }

    /// <summary>
    /// The threshold value used to determine divergence.
    /// </summary>
    public double Threshold { get; init; }

    /// <summary>
    /// Descriptive message about the validation result.
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Number of historical records used in the validation.
    /// </summary>
    public int HistoricalRecordCount { get; init; }
}
