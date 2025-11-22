using DataQuality.Validation.FixedIncome.Models;
using DataQuality.Validation.FixedIncome.Services.Statistics;
using DataQuality.Validation.FixedIncome.Services.Validation;
using FluentAssertions;

namespace DataQuality.Tests.FixedIncome.Services.Validation;

/// <summary>
/// Unit tests for the FixedIncomeValidator class.
/// </summary>
public class FixedIncomeValidatorTests
{
    private readonly IFixedIncomeValidator _validator;

    public FixedIncomeValidatorTests()
    {
        var calculator = new MahalanobisCalculator();
        _validator = new FixedIncomeValidator(calculator);
    }

    [Fact]
    public void Validate_WithNormalPosition_ShouldNotDetectDivergence()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = new DateTime(2025, 12, 31), PositionDate = referenceDate },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = new DateTime(2026, 1, 2), PositionDate = referenceDate },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = new DateTime(2025, 12, 29), PositionDate = referenceDate },
            new() { MarketPrice = 1001m, CurvePrice = 1002m, MaturityDate = new DateTime(2025, 12, 30), PositionDate = referenceDate }
        };

        var newPosition = new FixedIncomePosition
        {
            Id = "TEST-001",
            MarketPrice = 1000.5m,
            CurvePrice = 1001.5m,
            MaturityDate = new DateTime(2025, 12, 31),
            PositionDate = referenceDate
        };

        // Act
        var result = _validator.Validate(newPosition, historicalData, threshold: 3.0);

        // Assert
        result.Should().NotBeNull();
        result.HasDivergence.Should().BeFalse();
        result.NewPosition.Should().Be(newPosition);
        result.MahalanobisDistance.Should().BeLessThan(3.0);
        result.Threshold.Should().Be(3.0);
        result.HistoricalRecordCount.Should().Be(4);
        result.Message.Should().Contain("No divergence detected");
    }

    [Fact]
    public void Validate_WithOutlierPosition_ShouldDetectDivergence()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        
        // Create more historical data with tight clustering
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = new DateTime(2025, 12, 31), PositionDate = referenceDate },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = new DateTime(2026, 1, 2), PositionDate = referenceDate },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = new DateTime(2025, 12, 29), PositionDate = referenceDate },
            new() { MarketPrice = 1001m, CurvePrice = 1002m, MaturityDate = new DateTime(2025, 12, 30), PositionDate = referenceDate },
            new() { MarketPrice = 1000.5m, CurvePrice = 1001.5m, MaturityDate = new DateTime(2025, 12, 31), PositionDate = referenceDate },
            new() { MarketPrice = 1001.5m, CurvePrice = 1002.5m, MaturityDate = new DateTime(2026, 1, 1), PositionDate = referenceDate }
        };

        // Outlier: prices and maturity EXTREMELY different
        var newPosition = new FixedIncomePosition
        {
            Id = "TEST-002",
            MarketPrice = 10000m, // 10x different
            CurvePrice = 10000m, // 10x different
            MaturityDate = new DateTime(2035, 12, 31), // 10 years different
            PositionDate = referenceDate
        };

        // Act
        var result = _validator.Validate(newPosition, historicalData, threshold: 3.0);

        // Assert
        result.Should().NotBeNull();
        result.HasDivergence.Should().BeTrue();
        result.NewPosition.Should().Be(newPosition);
        result.MahalanobisDistance.Should().BeGreaterThan(3.0);
        result.Threshold.Should().Be(3.0);
        result.Message.Should().Contain("Divergence detected");
    }

    [Fact]
    public void Validate_WithCustomThreshold_ShouldRespectThreshold()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = new DateTime(2025, 12, 31), PositionDate = referenceDate },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = new DateTime(2026, 1, 2), PositionDate = referenceDate },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = new DateTime(2025, 12, 29), PositionDate = referenceDate }
        };

        var newPosition = new FixedIncomePosition
        {
            MarketPrice = 1010m, // Slightly different
            CurvePrice = 1011m,
            MaturityDate = new DateTime(2025, 12, 31),
            PositionDate = referenceDate
        };

        // Act - Use a very low threshold
        var result = _validator.Validate(newPosition, historicalData, threshold: 0.5);

        // Assert
        result.Threshold.Should().Be(0.5);
        // With a low threshold, this should be detected as divergence
        result.HasDivergence.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithNullNewPosition_ShouldThrowArgumentNullException()
    {
        // Arrange
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = DateTime.Today },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = DateTime.Today }
        };

        // Act & Assert
        var act = () => _validator.Validate(null!, historicalData);
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("newPosition");
    }

    [Fact]
    public void Validate_WithNullHistoricalData_ShouldThrowArgumentNullException()
    {
        // Arrange
        var newPosition = new FixedIncomePosition
        {
            MarketPrice = 1000m,
            CurvePrice = 1001m,
            MaturityDate = DateTime.Today
        };

        // Act & Assert
        var act = () => _validator.Validate(newPosition, null!);
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("historicalData");
    }

    [Fact]
    public void Validate_WithInsufficientHistoricalData_ShouldThrowArgumentException()
    {
        // Arrange
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = DateTime.Today }
        };

        var newPosition = new FixedIncomePosition
        {
            MarketPrice = 1000m,
            CurvePrice = 1001m,
            MaturityDate = DateTime.Today
        };

        // Act & Assert
        var act = () => _validator.Validate(newPosition, historicalData);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*at least 2 positions*");
    }

    [Fact]
    public void Validate_ShouldPopulateAllResultProperties()
    {
        // Arrange
        var referenceDate = new DateTime(2025, 1, 1);
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = new DateTime(2025, 12, 31), PositionDate = referenceDate },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = new DateTime(2026, 1, 2), PositionDate = referenceDate },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = new DateTime(2025, 12, 29), PositionDate = referenceDate }
        };

        var newPosition = new FixedIncomePosition
        {
            Id = "TEST-003",
            ClientId = "CLIENT-001",
            SecurityId = "SEC-XYZ",
            MarketPrice = 1001m,
            CurvePrice = 1002m,
            MaturityDate = new DateTime(2025, 12, 30),
            PositionDate = referenceDate
        };

        // Act
        var result = _validator.Validate(newPosition, historicalData, threshold: 3.0);

        // Assert
        result.NewPosition.Should().NotBeNull();
        result.NewPosition.Id.Should().Be("TEST-003");
        result.NewPosition.ClientId.Should().Be("CLIENT-001");
        result.NewPosition.SecurityId.Should().Be("SEC-XYZ");
        result.MahalanobisDistance.Should().BeGreaterOrEqualTo(0);
        result.Threshold.Should().Be(3.0);
        result.HistoricalRecordCount.Should().Be(3);
        result.Message.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Validate_WithNoPositionDate_ShouldUseTodayAsReference()
    {
        // Arrange
        var historicalData = new List<FixedIncomePosition>
        {
            new() { MarketPrice = 1000m, CurvePrice = 1001m, MaturityDate = DateTime.Today.AddDays(365) },
            new() { MarketPrice = 1002m, CurvePrice = 1003m, MaturityDate = DateTime.Today.AddDays(370) },
            new() { MarketPrice = 999m, CurvePrice = 1000m, MaturityDate = DateTime.Today.AddDays(360) }
        };

        var newPosition = new FixedIncomePosition
        {
            MarketPrice = 1000m,
            CurvePrice = 1001m,
            MaturityDate = DateTime.Today.AddDays(365)
            // No PositionDate set
        };

        // Act
        var result = _validator.Validate(newPosition, historicalData);

        // Assert
        result.Should().NotBeNull();
        result.HistoricalRecordCount.Should().Be(3);
    }

    [Fact]
    public void Constructor_WithNullCalculator_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var act = () => new FixedIncomeValidator(null!);
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("mahalanobisCalculator");
    }
}
