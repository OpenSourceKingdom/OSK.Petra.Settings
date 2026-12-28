using Godot;
using OSK.Petra.Godot.Settings.Scripts;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Godot.Settings.Components;

/// <summary>
/// Shows a number setting as a slider.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Every number type is supported. Whole number settings only allow whole numbers on the slider.</item>
/// <item>The setting's min and max are used for the slider. If one isn't set, the slider keeps the one from the scene.</item>
/// <item>Set the slider's step in the scene. Godot's default is 1, which is too big for values between 0 and 1.</item>
/// <item>The value label is optional, and shows the current number with up to 3 decimals.</item>
/// </list>
/// </remarks>
[GlobalClass]
public partial class NumericSliderComponent : SettingComponent
{
    #region Variables

    [Export]
    private Label _nameLabel;

    [Export]
    private Label _valueLabel;

    [Export]
    private HSlider _slider;

    #endregion

    #region SettingComponent Overrides

    /// <inheritdoc/>
    protected override void InitializeComponent(ISettingHandle settingHandle)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_slider);

        _nameLabel.Text = settingHandle.SettingName;

        if (settingHandle.Setting is not INumericSetting setting)
        {
            GD.PushError($"The setting {settingHandle.SettingName}, of type '{settingHandle.Setting.GetType().FullName}', can not be shown as a slider because it is not a number setting.");
            return;
        }

        if (setting.Min is null)
        {
            GD.PushWarning($"The numeric slider setting component for {setting.Name} does not have a minimum value set!");
        }
        else
        {
            _slider.MinValue = setting.Min.Value;
        }

        if (setting.Max is null)
        {
            GD.PushWarning($"The numeric slider setting component for {setting.Name} does not have a maximum value set!");
        }
        else
        {
            _slider.MaxValue = setting.Max.Value;
        }

        _slider.Rounded = setting.IsWholeNumber;
        _slider.ValueChanged += newValue => ChangeValue(setting.ConvertValue(newValue));
    }

    /// <inheritdoc/>
    protected override void RefreshComponent()
    {
        if (SettingHandle.Setting is not INumericSetting)
        {
            return;
        }

        var value = SettingHandle.GetRawValue();
        _slider.SetValueNoSignal(Convert.ToDouble(value));
        if (_valueLabel is not null)
        {
            _valueLabel.Text = $"{value:0.###}";
        }
    }

    #endregion

    #region Helpers

    private void ChangeValue(object value)
    {
        if (!UpdateValue(value).IsSuccessful)
        {
            // The slider already moved, so it has to go back to the value the setting kept
            RefreshComponent();
        }
    }

    #endregion
}
