using System;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

public abstract class SettingFactory<TAttribute, TValue>: SettingFactory<TAttribute>
    where TAttribute: GameSettingAttribute<TValue>
{
    #region SettingFactory Overrides

    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TAttribute? settingAttribute)
    {
        var expectedPropertyType = typeof(TValue);
        if (!expectedPropertyType.IsAssignableFrom(propertyInfo.PropertyType))
        {
            throw new InvalidOperationException($"Setting Factory <-> Setting Type Mismatch. Setting Factory '{GetType().FullName}' expects properties of type '{expectedPropertyType.FullName}' but the provided setting '{name}' was of type '{propertyInfo.PropertyType.FullName}'");
        }

        var defaultValue = settingAttribute is null
            ? default
            : settingAttribute.Default;
        return BuildSetting(propertyInfo, name, description, category, defaultValue, settingAttribute);
    }

    #endregion

    #region Helpers

    protected abstract ISetting<TValue> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TValue? defaultValue, TAttribute? settingAttribute);

    #endregion
}
