using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System;
using System.Globalization;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A number setting.
/// </summary>
/// <typeparam name="TNumeric">The type of the setting's value.</typeparam>
public class NumericSetting<TNumeric>: Setting<TNumeric, NumericSettingOptions<TNumeric>>, INumericSetting
    where TNumeric: struct, IComparable<TNumeric>
{
    #region Constructors

    /// <summary>
    /// Creates a setting without a description or category.
    /// </summary>
    public NumericSetting(string name, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : this(name, null, null, defaultValue, options)
    {
    }

    /// <summary>
    /// Creates a setting without a category.
    /// </summary>
    public NumericSetting(string name, string? description, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : this(name, description, null, defaultValue, options)
    {
    }

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <param name="options">The values the setting accepts, or null to accept any number.</param>
    /// <exception cref="ArgumentException">The name is empty, or the options contradict each other.</exception>
    public NumericSetting(string name, string? description, string? category, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : base(name, description, category, defaultValue, options ?? NumericSettingOptions<TNumeric>.Default)
    {
    }

    #endregion

    #region INumericSetting

    /// <inheritdoc/>
    public double? Min => ToDouble(Options.Min);

    /// <inheritdoc/>
    public double? Max => ToDouble(Options.Max);

    /// <inheritdoc/>
    public bool IsWholeNumber => typeof(TNumeric) != typeof(float) && typeof(TNumeric) != typeof(double) && typeof(TNumeric) != typeof(decimal);

    /// <inheritdoc/>
    public object ConvertValue(double value)
    {
        var number = IsWholeNumber
            ? Math.Round(value, MidpointRounding.AwayFromZero)
            : value;

        try
        {
            return Convert.ChangeType(number, typeof(TNumeric), CultureInfo.InvariantCulture);
        }
        catch (OverflowException)
        {
            // There is no generic way to get a number type's limits in .NET Standard, but they all have these fields
            var limitName = number < 0 ? nameof(int.MinValue) : nameof(int.MaxValue);
            return typeof(TNumeric).GetField(limitName)!.GetValue(null)!;
        }
    }

    private static double? ToDouble(TNumeric? value)
        => value.HasValue ? Convert.ToDouble(value.Value, CultureInfo.InvariantCulture) : null;

    #endregion

    #region Setting Overrides

    /// <inheritdoc/>
    public override Output Validate(TNumeric value)
    {
        if (Options.Min.HasValue && value.CompareTo(Options.Min.Value) < 0)
        {
            return Out.InvalidRequest($"The numeric setting {Name} must be greater than or equal to {Options.Min}.");
        }
        if (Options.Max.HasValue && value.CompareTo(Options.Max.Value) > 0)
        {
            return Out.InvalidRequest($"The numeric setting {Name} must be less than or equal to {Options.Max}.");
        }

        var zeroComparison = value.CompareTo(default); // Zero comparison for numerics 

        switch (Options.RangeValidation)
        {
            case NumericRangeValidationType.LessThanZero:
                if (zeroComparison >= 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must be less than zero.");
                }
                break;
            case NumericRangeValidationType.GreaterThanZero:
                if (zeroComparison <= 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must be greater than zero.");
                }
                break;
            case NumericRangeValidationType.LessThanOrEqualToZero:
                if (zeroComparison > 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must less than or equal to zero.");
                }
                break;
            case NumericRangeValidationType.GreaterThanOrEqualToZero:
                if (zeroComparison < 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must be greater than or equal to zero.");
                }
                break;
            case NumericRangeValidationType.NonZero:
                if (zeroComparison is 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must not be zero.");
                }
                break;
            case NumericRangeValidationType.Zero:
                if (zeroComparison != 0)
                {
                    return Out.InvalidRequest($"The numeric setting {Name} must be zero.");
                }
                break;
        }

        return Out.Success();
    }

    #endregion
}
