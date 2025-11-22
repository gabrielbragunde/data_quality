using DataQuality.Validation.FixedIncome.Helpers;
using DataQuality.Validation.FixedIncome.Models;
using FluentAssertions;

namespace DataQuality.Tests.FixedIncome.Helpers;

/// <summary>
/// Unit tests for the PositionConverter helper class.
/// </summary>
public class PositionConverterTests
{
    [Fact]
    public void ToVector_ShouldConvertPositionToVector_WithCorrectValues()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var position = new FixedIncomePosition
        {
            MarketPrice = 1000.50m,
            CurvePrice = 1001.00m,
            MaturityDate = new DateTime(2025, 12, 31) // 364 days from reference
        };

        // Act
        var vector = PositionConverter.ToVector(position, referenceDate);

        // Assert
        vector.Should().HaveCount(3);
        vector[0].Should().Be(1000.50); // Market Price
        vector[1].Should().Be(1001.00); // Curve Price
        vector[2].Should().Be(364); // Days to maturity
    }

    [Fact]
    public void ToVector_ShouldCalculateDaysToMaturity_Correctly()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 15);
        var position = new FixedIncomePosition
        {
            MarketPrice = 950.00m,
            CurvePrice = 951.00m,
            MaturityDate = new DateTime(2025, 2, 14) // 30 days
        };

        // Act
        var vector = PositionConverter.ToVector(position, referenceDate);

        // Assert
        vector[2].Should().Be(30); // Days to maturity
    }

    [Fact]
    public void ToMatrix_ShouldConvertMultiplePositions_ToMatrix()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var positions = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = new DateTime(2025, 12, 31) },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = new DateTime(2026, 1, 1) },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = new DateTime(2025, 11, 30) }
        };

        // Act
        var matrix = PositionConverter.ToMatrix(positions, referenceDate);

        // Assert
        matrix.Should().HaveCount(3);
        matrix[0].Should().HaveCount(3);
        matrix[1].Should().HaveCount(3);
        matrix[2].Should().HaveCount(3);
        
        matrix[0][0].Should().Be(1000.0);
        matrix[1][0].Should().Be(1002.0);
        matrix[2][0].Should().Be(999.0);
    }

    [Fact]
    public void ToMatrix_WithEmptyList_ShouldReturnEmptyMatrix()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var positions = new List<FixedIncomePosition>();

        // Act
        var matrix = PositionConverter.ToMatrix(positions, referenceDate);

        // Assert
        matrix.Should().BeEmpty();
    }
}
