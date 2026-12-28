using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class BooleanSettingFactory : SettingFactory<BooleanSettingAttribute, bool>
{
    #region SettingFactory Overrides

    protected override ISetting<bool> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, bool defaultValue, BooleanSettingAttribute? settingAttribute)
        => new BooleanSetting(name, description, category, defaultValue);

    #endregion
}
