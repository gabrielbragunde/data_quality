namespace DataQuality.Validation.FixedIncome.Services.Statistics;

/// <summary>
/// Interface for calculating Mahalanobis distance.
/// </summary>
public interface IMahalanobisCalculator
{
    /// <summary>
    /// Calculates the Mahalanobis distance of a new point from the distribution of historical data.
    /// </summary>
    /// <param name="newPoint">The new data point to evaluate.</param>
    /// <param name="historicalData">Matrix of historical data points (each row is an observation).</param>
    /// <returns>The Mahalanobis distance value.</returns>
    /// <exception cref="ArgumentException">Thrown when data dimensions are invalid or insufficient data is provided.</exception>
    double Calculate(double[] newPoint, double[][] historicalData);
}
