namespace DataQuality.Validation.FixedIncome.Helpers;

using DataQuality.Validation.FixedIncome.Models;

/// <summary>
/// Helper class to convert fixed income positions into numerical vectors for statistical analysis.
/// </summary>
public static class PositionConverter
{
    /// <summary>
    /// Converts a single fixed income position into a numerical vector.
    /// The vector contains: [MarketPrice, CurvePrice, DaysToMaturity]
    /// </summary>
    /// <param name="position">The position to convert.</param>
    /// <param name="referenceDate">The reference date to calculate days to maturity.</param>
    /// <returns>A double array representing the position.</returns>
    public static double[] ToVector(FixedIncomePosition position, DateTime referenceDate)
    {
        var daysToMaturity = (position.MaturityDate - referenceDate).TotalDays;
        
        return new double[]
        {
            (double)position.MarketPrice,
            (double)position.CurvePrice,
            daysToMaturity
        };
    }

    /// <summary>
    /// Converts multiple fixed income positions into a numerical matrix.
    /// Each row represents a position with: [MarketPrice, CurvePrice, DaysToMaturity]
    /// </summary>
    /// <param name="positions">The positions to convert.</param>
    /// <param name="referenceDate">The reference date to calculate days to maturity.</param>
    /// <returns>A jagged array where each row is a position vector.</returns>
    public static double[][] ToMatrix(IEnumerable<FixedIncomePosition> positions, DateTime referenceDate)
    {
        return positions
            .Select(p => ToVector(p, referenceDate))
            .ToArray();
    }
}
