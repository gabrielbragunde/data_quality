namespace DataQuality.Validation.FixedIncome.Services.Statistics;

using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.Statistics;

/// <summary>
/// Implementation of Mahalanobis distance calculator using MathNet.Numerics.
/// </summary>
public class MahalanobisCalculator : IMahalanobisCalculator
{
    /// <summary>
    /// Calculates the Mahalanobis distance of a new point from the distribution of historical data.
    /// The Mahalanobis distance measures how many standard deviations away a point is from the mean
    /// of the distribution, taking into account the correlations between variables.
    /// </summary>
    /// <param name="newPoint">The new data point to evaluate.</param>
    /// <param name="historicalData">Matrix of historical data points (each row is an observation).</param>
    /// <returns>The Mahalanobis distance value.</returns>
    /// <exception cref="ArgumentException">Thrown when data dimensions are invalid or insufficient data is provided.</exception>
    public double Calculate(double[] newPoint, double[][] historicalData)
    {
        if (newPoint == null || newPoint.Length == 0)
            throw new ArgumentException("New point cannot be null or empty.", nameof(newPoint));

        if (historicalData == null || historicalData.Length < 2)
            throw new ArgumentException("Historical data must contain at least 2 observations.", nameof(historicalData));

        var dimensions = newPoint.Length;
        
        if (historicalData.Any(row => row.Length != dimensions))
            throw new ArgumentException("All data points must have the same dimensions.", nameof(historicalData));

        // Calculate mean vector
        var mean = CalculateMean(historicalData, dimensions);

        // Calculate covariance matrix
        var covarianceMatrix = CalculateCovarianceMatrix(historicalData, mean);

        // Convert to MathNet vectors and matrices
        var newPointVector = Vector<double>.Build.DenseOfArray(newPoint);
        var meanVector = Vector<double>.Build.DenseOfArray(mean);
        var covMatrix = Matrix<double>.Build.DenseOfArray(covarianceMatrix);

        // Calculate difference from mean
        var diff = newPointVector - meanVector;

        // Calculate Mahalanobis distance: sqrt((x - μ)ᵀ Σ⁻¹ (x - μ))
        // Use PseudoInverse for better numerical stability with near-singular matrices
        try
        {
            // Add small regularization to diagonal for numerical stability
            var epsilon = 1e-8;
            for (int i = 0; i < covMatrix.RowCount; i++)
            {
                covMatrix[i, i] += epsilon;
            }
            
            var invCovMatrix = covMatrix.PseudoInverse();
            var mahalanobisSquared = diff.DotProduct(invCovMatrix * diff);
            
            // Ensure the result is valid and non-negative
            if (double.IsNaN(mahalanobisSquared) || double.IsInfinity(mahalanobisSquared))
            {
                throw new InvalidOperationException("Mahalanobis distance calculation resulted in NaN or Infinity. The covariance matrix may be singular or the data may have insufficient variance.");
            }
            
            return Math.Sqrt(Math.Max(0, mahalanobisSquared)); // Ensure non-negative due to numerical errors
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw our custom exception
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to calculate Mahalanobis distance. The covariance matrix may be singular.", ex);
        }
    }

    /// <summary>
    /// Calculates the mean vector of the historical data.
    /// </summary>
    private double[] CalculateMean(double[][] data, int dimensions)
    {
        var mean = new double[dimensions];
        var n = data.Length;

        for (int i = 0; i < dimensions; i++)
        {
            mean[i] = data.Average(row => row[i]);
        }

        return mean;
    }

    /// <summary>
    /// Calculates the covariance matrix of the historical data.
    /// </summary>
    private double[,] CalculateCovarianceMatrix(double[][] data, double[] mean)
    {
        var n = data.Length;
        var dimensions = mean.Length;
        var covMatrix = new double[dimensions, dimensions];

        for (int i = 0; i < dimensions; i++)
        {
            for (int j = 0; j < dimensions; j++)
            {
                double sum = 0;
                for (int k = 0; k < n; k++)
                {
                    sum += (data[k][i] - mean[i]) * (data[k][j] - mean[j]);
                }
                covMatrix[i, j] = sum / (n - 1); // Using n-1 for sample covariance
            }
        }

        return covMatrix;
    }
}
