using System;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Options;

public class NumericSettingOptions<TNumeric>: ISettingOptions
    where TNumeric : struct, IComparable<TNumeric>
{
    #region Static

    public static NumericSettingOptions<TNumeric> Default => new()
    {
        Min = null,
        Max = null,
        RangeValidation = NumericRangeValidationType.All
    };

    #endregion

    #region Variables

    public TNumeric? Min { get; set; }

    public TNumeric? Max { get; set; }

    public NumericRangeValidationType RangeValidation { get; set; }

    #endregion

    #region Helpers

    public void Validate()
    {
        if (Min.HasValue && Max.HasValue && Min.Value.CompareTo(Max.Value) > 0)
        {
            throw new ArgumentException($"The numeric setting min {Min.Value} can not be greater than the max {Max.Value}");
        }
    }

    #endregion
}
