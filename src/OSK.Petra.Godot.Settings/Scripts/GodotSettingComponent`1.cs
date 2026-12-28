using Godot;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Godot.Settings.Scripts;

public abstract partial class GodotSettingComponent<TSetting, TValue> : GodotSettingComponent
    where TSetting: ISetting<TValue>
{
    #region GodotSettingComponent Overrides

    protected override void InitializeComponent(ISettingHandle settingHandle)
    {
        if (settingHandle is ISettingHandle<TValue> typedHandle && settingHandle.Setting is TSetting setting)
        {
            InitializeComponent(setting, typedHandle.CurrentValue);
        }
        else
        {
            GD.PrintRich($"Setting <-> Setting Componennt Mismatch: an attempt was made to set the setting, of type '{settingHandle.Setting.GetType().FullName}', to a setting component of type '{GetType().FullName}' but the component can only handle settings of type '{typeof(TValue).FullName}'");
        }
    }

    #endregion

    #region Helpers

    protected abstract void InitializeComponent(TSetting setting, TValue currentValue);

    #endregion
}
