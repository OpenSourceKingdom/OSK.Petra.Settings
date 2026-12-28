using System;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings;

public abstract class SettingFactory : ISettingFactory
{
    #region ISettingFactory

    public ISetting BuildSetting(PropertyInfo propertyInfo, GameSettingAttribute? settingAttribute = null)
    {
        if (propertyInfo is null)
        {
            throw new ArgumentNullException(nameof(propertyInfo));
        }

        return BuildSetting(propertyInfo, settingAttribute?.Name ?? SettingNameFormatter.FormatName(propertyInfo.Name),
            settingAttribute?.Description, settingAttribute?.Category, settingAttribute);
    }

    #endregion

    #region Helpers

    protected abstract ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, GameSettingAttribute? settingAttribute);

    #endregion
}
