using OSK.Operations.Outputs.Models;
using System;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal abstract class SettingHandle(ISetting setting): ISettingHandle
{
    #region ISettingHandle

    public event Action<object?>? OnSettingChanged;

    public ISetting Setting => setting;

    public string SettingName { get; internal set; } = setting.Name;

    public string? SettingCategory { get; internal set; } = setting.Category;

    public string? SettingDescription { get; internal set; } = setting.Description;

    public abstract Output SetValue(object? value);
    public abstract object? GetRawValue();

    #endregion

    #region Helpers

    protected void TriggerChangeEvent(object? value)
        => OnSettingChanged?.Invoke(value);
    
    #endregion
}
