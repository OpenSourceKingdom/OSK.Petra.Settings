using Godot;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Godot.Settings.Scripts;

/// <summary>
/// A base class for UI components that show a setting.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>When you know the setting's type, use <see cref="GodotSettingComponent{TSetting, TValue}"/> instead.</item>
/// <item>The component follows changes to the setting while it's in the scene tree, including when changes are undone or reset.</item>
/// </list>
/// </remarks>
[GlobalClass]
public abstract partial class GodotSettingComponent: Control, ISettingComponent
{
    #region ISettingComponent

    /// <inheritdoc/>
    public event Action<SettingChangedEvent> OnSettingsChanged;

    #endregion

    #region Api

    /// <summary>
    /// Sets the setting that the component shows. This can only be done once.
    /// </summary>
    /// <param name="settingHandle">The setting to show.</param>
    /// <exception cref="ArgumentNullException">The handle or its setting is null.</exception>
    /// <exception cref="InvalidOperationException">The component already shows a setting.</exception>
    public void Initialize(ISettingHandle settingHandle)
    {
        ArgumentNullException.ThrowIfNull(settingHandle);
        ArgumentNullException.ThrowIfNull(settingHandle.Setting);
        if (SettingHandle is not null)
        {
            throw new InvalidOperationException($"The setting component is already initialized for the setting {SettingHandle.SettingName}.");
        }

        SettingHandle = settingHandle;
        InitializeComponent(settingHandle);

        // The handle outlives the component, so it can only be listened to while the component is in the tree
        TreeEntered += StartListening;
        TreeExiting += StopListening;
        if (IsInsideTree())
        {
            StartListening();
        }
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The setting the component shows.
    /// </summary>
    protected ISettingHandle SettingHandle { get; private set; }

    /// <summary>
    /// Sets up the component for a setting. The value doesn't have to be shown yet, <see cref="RefreshComponent"/> does that.
    /// </summary>
    /// <param name="settingHandle">The setting to show.</param>
    protected abstract void InitializeComponent(ISettingHandle settingHandle);

    /// <summary>
    /// Shows the setting's current value. Called when the component enters the scene tree and whenever the value changes.
    /// </summary>
    protected abstract void RefreshComponent();

    /// <summary>
    /// Changes the setting's value. Call this when the player uses the component.
    /// </summary>
    /// <param name="value">The new value.</param>
    /// <returns>A successful output, or an error if the value is invalid.</returns>
    protected Output UpdateValue(object value)
    {
        var output = SettingHandle.SetValue(value);
        if (output.IsSuccessful)
        {
            OnSettingsChanged?.Invoke(new SettingValueChangedEvent(value));
        }

        return output;
    }

    private void StartListening()
    {
        SettingHandle.OnSettingChanged += HandleSettingChanged;
        RefreshComponent();
    }

    private void StopListening()
        => SettingHandle.OnSettingChanged -= HandleSettingChanged;

    private void HandleSettingChanged(object value)
        => RefreshComponent();

    #endregion
}
