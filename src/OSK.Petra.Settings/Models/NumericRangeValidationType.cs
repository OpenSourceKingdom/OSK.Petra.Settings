namespace OSK.Petra.Settings.Models;

/// <summary>
/// How a number is checked against zero.
/// </summary>
public enum NumericRangeValidationType
{
    /// <summary>
    /// Any number is allowed.
    /// </summary>
    All,

    /// <summary>
    /// Only numbers below zero.
    /// </summary>
    LessThanZero,

    /// <summary>
    /// Only zero and numbers below it.
    /// </summary>
    LessThanOrEqualToZero,

    /// <summary>
    /// Only zero.
    /// </summary>
    Zero,

    /// <summary>
    /// Any number except zero.
    /// </summary>
    NonZero,

    /// <summary>
    /// Only zero and numbers above it.
    /// </summary>
    GreaterThanOrEqualToZero,

    /// <summary>
    /// Only numbers above zero.
    /// </summary>
    GreaterThanZero
}
