using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class StringSettingFactory : SettingFactory<StringSettingAttribute, string>
{
    #region SettingFactory Overrides

    protected override ISetting<string> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, string? defaultValue, StringSettingAttribute? settingAttribute)
        => new StringSetting(name, settingAttribute?.InputType ?? StringInputType.AlphaNumeric, description, category, defaultValue, settingAttribute?.GetOptions());

    #endregion
}
