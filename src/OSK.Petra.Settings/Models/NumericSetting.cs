using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Models;

public class NumericSetting<TNumeric>: Setting<TNumeric, NumericSettingOptions<TNumeric>>
    where TNumeric: struct, IComparable<TNumeric>
{
    #region Constructors

    public NumericSetting(string name, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : this(name, null, null, defaultValue, options)
    {
    }

    public NumericSetting(string name, string? description, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : this(name, description, null, defaultValue, options)
    {
    }

    public NumericSetting(string name, string? description, string? category, TNumeric defaultValue = default, NumericSettingOptions<TNumeric>? options = null)
        : base(name, description, category, defaultValue, options ?? NumericSettingOptions<TNumeric>.Default)
    {
    }

    #endregion

    #region Setting Overrides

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
