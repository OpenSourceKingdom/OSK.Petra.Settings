using Godot;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Godot.Settings.Scripts;

/// <summary>
/// A base class for UI components that show a specific type of setting.
/// </summary>
/// <typeparam name="TSetting">The type of the setting.</typeparam>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public abstract partial class GodotSettingComponent<TSetting, TValue> : GodotSettingComponent
    where TSetting: ISetting<TValue>
{
    #region GodotSettingComponent Overrides

    /// <inheritdoc/>
    protected override void InitializeComponent(ISettingHandle settingHandle)
    {
        if (settingHandle is ISettingHandle<TValue> && settingHandle.Setting is TSetting setting)
        {
            InitializeComponent(setting);
        }
        else
        {
            GD.PushError($"Setting <-> Setting Component Mismatch: an attempt was made to set the setting, of type '{settingHandle.Setting.GetType().FullName}', to a setting component of type '{GetType().FullName}' but the component can only handle settings of type '{typeof(TSetting).FullName}'");
        }
    }

    /// <inheritdoc/>
    protected override void RefreshComponent()
    {
        if (SettingHandle is ISettingHandle<TValue> typedHandle && SettingHandle.Setting is TSetting)
        {
            DisplayValue(typedHandle.CurrentValue);
        }
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The setting's current value.
    /// </summary>
    protected TValue CurrentValue => ((ISettingHandle<TValue>)SettingHandle).CurrentValue;

    /// <summary>
    /// Sets up the component for a setting. The value doesn't have to be shown yet, <see cref="DisplayValue"/> does that.
    /// </summary>
    /// <param name="setting">The setting to show.</param>
    protected abstract void InitializeComponent(TSetting setting);

    /// <summary>
    /// Shows a value. Called when the component enters the scene tree and whenever the setting's value changes.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Don't change the setting from here. When updating a control, use a method that doesn't emit its changed signal, such as <c>SetValueNoSignal</c>.</item>
    /// </list>
    /// </remarks>
    /// <param name="value">The value to show.</param>
    protected abstract void DisplayValue(TValue value);

    #endregion
}
