using Godot;
using OSK.Petra.Godot.Settings.Scripts;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Godot.Settings.Components;

/// <summary>
/// Shows a <c>float</c> setting as a slider.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Only <c>float</c> settings are supported, not other number types.</item>
/// <item>The setting's min and max are used for the slider. If one isn't set, the slider keeps the one from the scene.</item>
/// <item>Set the slider's step in the scene. Godot's default is 1, which is too big for values between 0 and 1.</item>
/// </list>
/// </remarks>
[GlobalClass]
public partial class NumericSliderComponent : GodotSettingComponent<NumericSetting<float>, float>
{
    #region Variables

    [Export]
    private Label _nameLabel;

    [Export]
    private HSlider _slider;

    #endregion

    #region GodotSettingComponent Overrides

    /// <inheritdoc/>
    protected override void InitializeComponent(NumericSetting<float> setting)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_slider);

        _nameLabel.Text = SettingHandle.SettingName;

        if (setting.Options.Min is null)
        {
            GD.PushWarning($"The numeric slider setting component for {setting.Name} does not have a minimum value set!");
        }
        else
        {
            _slider.MinValue = setting.Options.Min.Value;
        }

        if (setting.Options.Max is null)
        {
            GD.PushWarning($"The numeric slider setting component for {setting.Name} does not have a maximum value set!");
        }
        else
        {
            _slider.MaxValue = setting.Options.Max.Value;
        }

        _slider.ValueChanged += newValue => UpdateValue((float)newValue);
    }

    /// <inheritdoc/>
    protected override void DisplayValue(float value)
        => _slider.SetValueNoSignal(value);

    #endregion
}
