using DataQuality.Validation.FixedIncome.Services.Statistics;
using FluentAssertions;

namespace DataQuality.Tests.FixedIncome.Services.Statistics;

/// <summary>
/// Unit tests for the MahalanobisCalculator class.
/// </summary>
public class MahalanobisCalculatorTests
{
    private readonly IMahalanobisCalculator _calculator;

    public MahalanobisCalculatorTests()
    {
        _calculator = new MahalanobisCalculator();
    }

    [Fact]
    public void Calculate_WithPointNearMean_ShouldReturnLowDistance()
    {
        // Arrange - Create historical data with similar values
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 },
            new[] { 102.0, 103.0, 370.0 },
            new[] { 99.0, 100.0, 360.0 },
            new[] { 101.0, 102.0, 368.0 },
            new[] { 100.5, 101.5, 366.0 }
        };

        // New point near the mean
        var newPoint = new[] { 100.5, 101.5, 366.0 };

        // Act
        var distance = _calculator.Calculate(newPoint, historicalData);

        // Assert
        distance.Should().BeLessThan(2.0); // Should be close to the distribution
    }

    [Fact]
    public void Calculate_WithOutlierPoint_ShouldReturnHighDistance()
    {
        // Arrange - Create historical data with similar values
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 },
            new[] { 102.0, 103.0, 370.0 },
            new[] { 99.0, 100.0, 360.0 },
            new[] { 101.0, 102.0, 368.0 },
            new[] { 100.5, 101.5, 366.0 }
        };

        // New point far from the mean (outlier)
        var newPoint = new[] { 500.0, 600.0, 1000.0 };

        // Act
        var distance = _calculator.Calculate(newPoint, historicalData);

        // Assert
        distance.Should().BeGreaterThan(10.0); // Should be far from the distribution
    }

    [Fact]
    public void Calculate_WithIdenticalPoint_ShouldHandleGracefully()
    {
        // Arrange - All historical points are identical
        var historicalData = new double[][]
        {
            new[] { 100.0, 100.0, 100.0 },
            new[] { 100.0, 100.0, 100.0 },
            new[] { 100.0, 100.0, 100.0 }
        };

        // Same point
        var newPoint = new[] { 100.0, 100.0, 100.0 };

        // Act & Assert - This should handle the singular matrix case
        // When all points are identical, covariance matrix is singular
        // The implementation may either throw or handle it gracefully
        var act = () => _calculator.Calculate(newPoint, historicalData);
        
        // Accept either exception or successful handling
        try
        {
            var distance = _calculator.Calculate(newPoint, historicalData);
            distance.Should().BeGreaterOrEqualTo(0); // If it handles it, distance should be valid
        }
        catch (InvalidOperationException ex)
        {
            ex.Message.Should().Contain("singular");
        }
    }

    [Fact]
    public void Calculate_WithNullNewPoint_ShouldThrowArgumentException()
    {
        // Arrange
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 },
            new[] { 102.0, 103.0, 370.0 }
        };

        // Act & Assert
        var act = () => _calculator.Calculate(null!, historicalData);
        act.Should().Throw<ArgumentException>()
            .WithParameterName("newPoint");
    }

    [Fact]
    public void Calculate_WithNullHistoricalData_ShouldThrowArgumentException()
    {
        // Arrange
        var newPoint = new[] { 100.0, 101.0, 365.0 };

        // Act & Assert
        var act = () => _calculator.Calculate(newPoint, null!);
        act.Should().Throw<ArgumentException>()
            .WithParameterName("historicalData");
    }

    [Fact]
    public void Calculate_WithInsufficientHistoricalData_ShouldThrowArgumentException()
    {
        // Arrange - Only one historical point (need at least 2)
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 }
        };
        var newPoint = new[] { 100.0, 101.0, 365.0 };

        // Act & Assert
        var act = () => _calculator.Calculate(newPoint, historicalData);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*at least 2 observations*");
    }

    [Fact]
    public void Calculate_WithMismatchedDimensions_ShouldThrowArgumentException()
    {
        // Arrange
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 },
            new[] { 102.0, 103.0 } // Different dimension
        };
        var newPoint = new[] { 100.0, 101.0, 365.0 };

        // Act & Assert
        var act = () => _calculator.Calculate(newPoint, historicalData);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*same dimensions*");
    }

    [Fact]
    public void Calculate_WithValidData_ShouldReturnNonNegativeDistance()
    {
        // Arrange
        var historicalData = new double[][]
        {
            new[] { 100.0, 101.0, 365.0 },
            new[] { 102.0, 103.0, 370.0 },
            new[] { 99.0, 100.0, 360.0 },
            new[] { 101.0, 102.0, 368.0 }
        };
        var newPoint = new[] { 100.0, 101.0, 365.0 };

        // Act
        var distance = _calculator.Calculate(newPoint, historicalData);

        // Assert
        distance.Should().BeGreaterOrEqualTo(0.0);
    }
}
