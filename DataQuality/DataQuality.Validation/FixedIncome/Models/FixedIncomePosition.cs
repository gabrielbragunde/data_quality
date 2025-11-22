namespace DataQuality.Validation.FixedIncome.Models;

/// <summary>
/// Represents a fixed income position record with market data and maturity information.
/// </summary>
public class FixedIncomePosition
{
    /// <summary>
    /// Unique identifier for the position (optional).
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// Client identifier (optional).
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Security identifier (optional).
    /// </summary>
    public string? SecurityId { get; set; }

    /// <summary>
    /// Market price of the fixed income security.
    /// </summary>
    public decimal MarketPrice { get; set; }

    /// <summary>
    /// Curve price of the fixed income security.
    /// </summary>
    public decimal CurvePrice { get; set; }

    /// <summary>
    /// Maturity date of the security.
    /// </summary>
    public DateTime MaturityDate { get; set; }

    /// <summary>
    /// Position date or valuation date (optional).
    /// </summary>
    public DateTime? PositionDate { get; set; }
}
