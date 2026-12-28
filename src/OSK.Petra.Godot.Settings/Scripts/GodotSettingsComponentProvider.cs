using Godot;
using System.Linq;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using OSK.Petra.Godot.Settings.Data;

namespace OSK.Petra.Godot.Settings.Scripts;

[GlobalClass]
public partial class GodotSettingsComponentProvider : Node, ISettingComponentProvider
{
    #region Variables

    [Export]
    private SettingComponentInformation _componentInformation;

    #endregion

    #region ISettingComponentProvider

    public ISettingComponent GetComponent(ISettingHandle settingHandle)
    {
        if (settingHandle is null)
        {
            return null;
        }

        var descriptor = _componentInformation?.Descriptors.FirstOrDefault(d => d.CanHandleSetting(settingHandle));
        var component = descriptor?.CreateComponent();
        component?.Initialize(settingHandle);

        return component;
    }

    #endregion
}
