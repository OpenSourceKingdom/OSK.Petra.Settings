using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using System.Reflection;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestCharSettingFactory : SettingFactory<GameSettingAttribute<char>, char>
{
    #region SettingFactory Overrides

    protected override ISetting<char> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, char defaultValue, GameSettingAttribute<char>? settingAttribute)
        => new TestCharSetting(name, defaultValue);

    #endregion
}
