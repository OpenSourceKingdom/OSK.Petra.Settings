using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

public interface ISettingComponentProvider
{
    ISettingComponent? GetComponent(ISettingHandle settingHandle);
}
