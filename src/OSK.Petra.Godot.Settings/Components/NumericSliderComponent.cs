using Godot;
using System;
using OSK.Petra.Settings.Models;
using OSK.Petra.Godot.Settings.Scripts;

namespace OSK.Petra.Godot.Settings.Components;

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

    protected override void InitializeComponent(NumericSetting<float> setting, float currentValue)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_slider);

        _nameLabel.Text = setting.Name;

        if (setting.Options.Min is null)
        {
            GD.PrintRich($"[color=yellow]Numeric Slide Component Warning:[/color] The numeric slider setting component for {setting.Name} does not have a minimum value set!");
        }
        else
        {
            _slider.MinValue = setting.Options.Min.Value;
        }

        if (setting.Options.Max is null)
        {
            GD.PrintRich($"[color=yellow]Numeric Slide Component Warning:[/color] The numeric slider setting component for {setting.Name} does not have a maximum value set!");
        }
        else
        {
            _slider.MaxValue = setting.Options.Max.Value;
        }

        // The slider clamps its value to the current range, so the range has to be set first
        _slider.Value = currentValue;

        _slider.ValueChanged += newValue => UpdateValue((float)newValue);
    }

    #endregion
}
