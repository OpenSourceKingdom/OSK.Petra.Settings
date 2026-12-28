using Godot;
using OSK.Petra.Godot.Settings.Scripts;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Godot.Settings.Components;

/// <summary>
/// Shows a single choice setting as a dropdown.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Any type of value is supported.</item>
/// <item>The items come from the setting, so any that were added to the dropdown in the scene are removed.</item>
/// <item>A choice without a name shows its value, and a choice's description is shown as a tooltip.</item>
/// <item>The dropdown is disabled when the setting has no choices.</item>
/// </list>
/// </remarks>
[GlobalClass]
public partial class SingleChoiceDropdownComponent : SettingComponent
{
    #region Variables

    [Export]
    private Label _nameLabel;

    [Export]
    private OptionButton _dropdown;

    private ISettingChoice[] _choices = [];

    #endregion

    #region SettingComponent Overrides

    /// <inheritdoc/>
    protected override void InitializeComponent(ISettingHandle settingHandle)
    {
        ArgumentNullException.ThrowIfNull(_nameLabel);
        ArgumentNullException.ThrowIfNull(_dropdown);

        _nameLabel.Text = settingHandle.SettingName;
        _dropdown.Clear();

        if (settingHandle.Setting is ISingleChoiceSetting setting)
        {
            _choices = [.. setting.GetChoices()];
        }
        else
        {
            GD.PushError($"The setting {settingHandle.SettingName}, of type '{settingHandle.Setting.GetType().FullName}', can not be shown as a dropdown because it is not a single choice setting.");
        }

        foreach (var choice in _choices)
        {
            _dropdown.AddItem(string.IsNullOrWhiteSpace(choice.Name) ? choice.GetRawValue()?.ToString() ?? string.Empty : choice.Name);
            _dropdown.SetItemTooltip(_dropdown.ItemCount - 1, choice.Description ?? string.Empty);
        }

        _dropdown.Disabled = _choices.Length == 0;
        _dropdown.ItemSelected += index => UpdateValue(_choices[index].GetRawValue());
    }

    /// <inheritdoc/>
    protected override void RefreshComponent()
    {
        var value = SettingHandle.GetRawValue();

        // Finds nothing (-1) when the value isn't one of the choices, which clears the dropdown's selection
        _dropdown.Select(Array.FindIndex(_choices, choice => Equals(choice.GetRawValue(), value)));
    }

    #endregion
}
