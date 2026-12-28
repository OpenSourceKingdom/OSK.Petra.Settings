using System;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class NumericSettingFactory<TNumeric> : SettingFactory<NumericSettingAttribute<TNumeric>, TNumeric>
    where TNumeric : struct, IComparable<TNumeric>
{
    #region SettingFactory Overrides

    protected override ISetting<TNumeric> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TNumeric defaultValue,
        NumericSettingAttribute<TNumeric>? settingAttribute)
        => new NumericSetting<TNumeric>(name, description, category, defaultValue, settingAttribute?.GetOptions());

    #endregion
}
