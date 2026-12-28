namespace OSK.Petra.Settings.Models;

public enum NumericRangeValidationType
{
    /// <summary>
    /// All numebrs ever to exist in the continuity of life itself
    /// </summary>
    All,

    /// <summary>
    /// Numbers less than 0
    /// </summary>
    LessThanZero,

    /// <summary>
    /// Numbers less than or equal to zero
    /// </summary>
    LessThanOrEqualToZero,   // (-∞, 0]

    /// <summary>
    /// Only Zero
    /// </summary>
    Zero,

    /// <summary>
    /// Not Zero
    /// </summary>
    NonZero,

    /// <summary>
    /// Numbers greather than or equal to zero
    /// </summary>
    GreaterThanOrEqualToZero,   // [0, ∞)

    /// <summary>
    /// Numbers greater than 0
    /// </summary>
    GreaterThanZero
}
