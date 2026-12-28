using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using System.Reflection;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestValueSettingFactory<TValue> : SettingFactory<GameSettingAttribute<TValue>, TValue>
{
    #region SettingFactory Overrides

    protected override ISetting<TValue> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TValue? defaultValue, GameSettingAttribute<TValue>? settingAttribute)
        => new TestValueSetting<TValue>(name, defaultValue);

    #endregion
}
