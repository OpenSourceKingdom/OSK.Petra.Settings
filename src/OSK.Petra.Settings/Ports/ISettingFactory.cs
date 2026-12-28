using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

public interface ISettingFactory
{
    ISetting BuildSetting(PropertyInfo propertyInfo, GameSettingAttribute? settingAttribute = null);
}
