using Godot;
using System;
using OSK.Petra.Settings.Models;
using OSK.Petra.Godot.Settings.Scripts;

namespace OSK.Petra.Godot.Settings.Components;

[GlobalClass]
public partial class BooleanSettingComponent : GodotSettingComponent<BooleanSetting, bool>
{
    #region Variables

    [Export]
    private Label _nameLabel;

    [Export]
    private Texture2D _offTexture;

    [Export]
    private Texture2D _onTexture;

    [Export]
    private TextureButton _button;

    #endregion

    #region GodotSettingComponent Overrides

    protected override void InitializeComponent(BooleanSetting setting, bool currentValue)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_button);
        ArgumentNullException.ThrowIfNull(_onTexture);
        ArgumentNullException.ThrowIfNull(_offTexture);

        _nameLabel.Text = setting.Name;
        _button.Pressed += () =>
        {
            currentValue = !currentValue;
            UpdateValue(currentValue);

            ToggleButton(currentValue);
        };

        ToggleButton(currentValue);
    }

    #endregion

    #region Helpers

    private void ToggleButton(bool on)
    {
        _button.TextureNormal = on
            ? _onTexture
            : _offTexture;
    }

    #endregion
}
