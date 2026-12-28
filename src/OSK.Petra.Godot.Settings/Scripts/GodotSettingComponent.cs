using Godot;
using OSK.Operations.Outputs.Models;
using System;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Godot.Settings.Scripts;

[GlobalClass]
public abstract partial class GodotSettingComponent: Control, ISettingComponent
{
    #region Variables

    private ISettingHandle _settingHandle;

    #endregion

    #region Api

    public event Action<SettingChangedEvent> OnSettingsChanged;

    public void Initialize(ISettingHandle settingHandle)
    {
        ArgumentNullException.ThrowIfNull(settingHandle);
        ArgumentNullException.ThrowIfNull(settingHandle.Setting);

        _settingHandle = settingHandle;
        InitializeComponent(settingHandle);
    }

    #endregion

    #region Helpers

    protected abstract void InitializeComponent(ISettingHandle settingHandle);

    protected Output UpdateValue(object value)
    {
        var output = _settingHandle.SetValue(value);
        if (output.IsSuccessful)
        {
            OnSettingsChanged?.Invoke(new SettingValueChangedEvent(value));
        }

        return output;
    }
    
    #endregion
}
