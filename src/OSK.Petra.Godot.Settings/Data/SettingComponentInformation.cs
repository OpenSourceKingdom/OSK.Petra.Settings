using Godot;

namespace OSK.Petra.Godot.Settings.Data;

[GlobalClass]
public partial class SettingComponentInformation: Resource
{
    [Export]
    public SettingsComponentDescriptor[] Descriptors { get; set; }
}
