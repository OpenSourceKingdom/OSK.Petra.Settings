using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

public abstract class SettingFactory<TAttribute>: SettingFactory
    where TAttribute: GameSettingAttribute
{
    #region SettingFactory Overrides

    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, GameSettingAttribute? settingAttribute)
        => BuildSetting(propertyInfo, name, description, category, settingAttribute as TAttribute);

    #endregion

    #region Helpers

    protected abstract ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TAttribute? settingAttribute);

    #endregion
}
