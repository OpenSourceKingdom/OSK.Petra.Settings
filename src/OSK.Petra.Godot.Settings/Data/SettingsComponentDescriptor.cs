using Godot;
using OSK.Petra.Settings.Models;
using OSK.Petra.Godot.Settings.Scripts;

namespace OSK.Petra.Godot.Settings.Data;

[GlobalClass]
public abstract partial class SettingsComponentDescriptor: Resource
{
    #region Variables

    [Export]
    private PackedScene _component;

    #endregion

    #region Api

    public abstract bool CanHandleSetting(ISettingHandle settingHandle);

    public GodotSettingComponent CreateComponent()
        => _component.Instantiate<GodotSettingComponent>();

    #endregion
}
