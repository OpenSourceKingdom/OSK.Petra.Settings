using Godot;
using OSK.Petra.Godot.Settings.Data;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using System.Linq;

namespace OSK.Petra.Godot.Settings.Scripts;

/// <summary>
/// Creates setting components from the scenes configured in the inspector.
/// </summary>
[GlobalClass]
public partial class GodotSettingsComponentProvider : Node, ISettingComponentProvider
{
    #region Variables

    [Export]
    private SettingComponentInformation _componentInformation;

    #endregion

    #region ISettingComponentProvider

    /// <inheritdoc/>
    public ISettingComponent GetComponent(ISettingHandle settingHandle)
    {
        if (settingHandle is null)
        {
            return null;
        }

        var descriptor = _componentInformation?.Descriptors?.FirstOrDefault(d => d.CanHandleSetting(settingHandle));
        if (descriptor is null)
        {
            GD.PushWarning($"The setting {settingHandle.SettingName} will not be shown because no component descriptor can handle settings of type '{settingHandle.Setting.GetType().FullName}'.");
            return null;
        }

        var component = descriptor.CreateComponent();
        component.Initialize(settingHandle);

        return component;
    }

    #endregion
}
