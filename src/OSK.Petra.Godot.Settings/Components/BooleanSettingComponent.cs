using Godot;
using OSK.Petra.Godot.Settings.Scripts;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Godot.Settings.Components;

/// <summary>
/// Shows an on/off setting as a button that switches between two textures.
/// </summary>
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

    /// <inheritdoc/>
    protected override void InitializeComponent(BooleanSetting setting)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_button);
        ArgumentNullException.ThrowIfNull(_onTexture);
        ArgumentNullException.ThrowIfNull(_offTexture);

        _nameLabel.Text = SettingHandle.SettingName;
        _button.Pressed += () => UpdateValue(!CurrentValue);
    }

    /// <inheritdoc/>
    protected override void DisplayValue(bool value)
    {
        _button.TextureNormal = value
            ? _onTexture
            : _offTexture;
    }

    #endregion
}
