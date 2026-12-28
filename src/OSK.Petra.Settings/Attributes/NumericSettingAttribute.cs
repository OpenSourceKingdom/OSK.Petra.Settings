using System;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a number setting and the range it has to be in.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>C# doesn't allow <c>decimal</c> values in attributes, so <see cref="Min"/>, <see cref="Max"/> and the default can't be set for decimals.</item>
/// </list>
/// </remarks>
/// <typeparam name="TNumeric">The type of the property.</typeparam>
public class NumericSettingAttribute<TNumeric>: GameSettingAttribute<TNumeric>
    where TNumeric : struct, IComparable<TNumeric>
{
    #region Variables

    private TNumeric? _min;
    private TNumeric? _max;

    /// <summary>
    /// The lowest allowed value. There's no lower limit when it isn't set.
    /// </summary>
    public TNumeric Min 
    { 
        get => _min.GetValueOrDefault();
        set => _min = value;
    }

    /// <summary>
    /// The highest allowed value. There's no upper limit when it isn't set.
    /// </summary>
    public TNumeric Max
    {
        get => _max.GetValueOrDefault();
        set => _max = value;
    }

    /// <summary>
    /// A check against zero, on top of <see cref="Min"/> and <see cref="Max"/>.
    /// </summary>
    public NumericRangeValidationType RangeValidation { get; set; } = NumericRangeValidationType.All;

    #endregion

    #region Helpers

    /// <summary>
    /// Creates the setting options for the attribute's values.
    /// </summary>
    public NumericSettingOptions<TNumeric> GetOptions()
        => new()
        {
            Max = _max,
            Min = _min,
            RangeValidation = RangeValidation
        };

    #endregion
}
