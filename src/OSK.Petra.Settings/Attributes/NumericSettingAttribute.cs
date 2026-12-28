using System;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Attributes;

public class NumericSettingAttribute<TNumeric>: GameSettingAttribute<TNumeric>
    where TNumeric : struct, IComparable<TNumeric>
{
    #region Variables

    private TNumeric? _min;
    private TNumeric? _max;

    public TNumeric Min 
    { 
        get => _min.GetValueOrDefault();
        set => _min = value;
    }

    public TNumeric Max
    {
        get => _max.GetValueOrDefault();
        set => _max = value;
    }

    public NumericRangeValidationType RangeValidation { get; set; } = NumericRangeValidationType.All;

    #endregion

    #region Helpers

    public NumericSettingOptions<TNumeric> GetOptions()
        => new()
        {
            Max = _max,
            Min = _min,
            RangeValidation = RangeValidation
        };

    #endregion
}
