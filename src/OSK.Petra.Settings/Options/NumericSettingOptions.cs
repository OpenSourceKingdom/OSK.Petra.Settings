using System;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Options;

/// <summary>
/// Decides which numbers a setting accepts.
/// </summary>
/// <typeparam name="TNumeric">The type of the setting's value.</typeparam>
public class NumericSettingOptions<TNumeric>: ISettingOptions
    where TNumeric : struct, IComparable<TNumeric>
{
    #region Static

    /// <summary>
    /// Options that accept any number.
    /// </summary>
    public static NumericSettingOptions<TNumeric> Default => new()
    {
        Min = null,
        Max = null,
        RangeValidation = NumericRangeValidationType.All
    };

    #endregion

    #region Variables

    /// <summary>
    /// The lowest allowed value, or null for no limit.
    /// </summary>
    public TNumeric? Min { get; set; }

    /// <summary>
    /// The highest allowed value, or null for no limit.
    /// </summary>
    public TNumeric? Max { get; set; }

    /// <summary>
    /// A check against zero, on top of <see cref="Min"/> and <see cref="Max"/>.
    /// </summary>
    public NumericRangeValidationType RangeValidation { get; set; }

    #endregion

    #region Helpers

    /// <inheritdoc/>
    public void Validate()
    {
        if (Min.HasValue && Max.HasValue && Min.Value.CompareTo(Max.Value) > 0)
        {
            throw new ArgumentException($"The numeric setting min {Min.Value} can not be greater than the max {Max.Value}");
        }
    }

    #endregion
}
