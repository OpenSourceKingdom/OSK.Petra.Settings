using Godot;
using OSK.Petra.Settings.Models;
using OSK.Petra.Godot.Settings.Scripts;

namespace OSK.Petra.Godot.Settings.Data;

/// <summary>
/// Decides which settings a component scene is used for.
/// </summary>
[GlobalClass]
public abstract partial class SettingsComponentDescriptor: Resource
{
    #region Variables

    [Export]
    private PackedScene _component;

    #endregion

    #region Api

    /// <summary>
    /// Checks whether the component can show a setting.
    /// </summary>
    /// <param name="settingHandle">The setting to show.</param>
    public abstract bool CanHandleSetting(ISettingHandle settingHandle);

    /// <summary>
    /// Creates the component from its scene.
    /// </summary>
    public GodotSettingComponent CreateComponent()
        => _component.Instantiate<GodotSettingComponent>();

    #endregion
}
