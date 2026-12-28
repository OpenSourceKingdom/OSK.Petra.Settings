using Godot;

namespace OSK.Petra.Godot.Settings.Data;

/// <summary>
/// Lists the components that can be used to show settings.
/// </summary>
[GlobalClass]
public partial class SettingComponentInformation: Resource
{
    /// <summary>
    /// The available components. The first one that can handle a setting is used, so put the most specific ones first.
    /// </summary>
    [Export]
    public SettingsComponentDescriptor[] Descriptors { get; set; }
}
