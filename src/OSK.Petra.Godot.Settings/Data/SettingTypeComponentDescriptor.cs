using Godot;
using Godot.Collections;
using OSK.Extensions.Petra.Godot.Roslyn;
using OSK.Petra.Settings.Models;
using System;
using System.Linq;
using System.Reflection;

namespace OSK.Petra.Godot.Settings.Data;

/// <summary>
/// Uses a component for a type of setting, and optionally only for the settings on one class or for one property.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Select a settings script in the inspector to only use the component for the settings declared on that class, then a property to only use it for that one.</item>
/// <item>Inherited properties have to be selected from the script of the class that declares them.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class SettingTypeComponentDescriptor : SettingsComponentDescriptor
{
    #region Variables

    private CSharpScript _settingsScript;

    [Export]
    private SettingType _componentSettingType;

    [Export]
    private CSharpScript SettingsScript
    {
        get => _settingsScript;
        set
        {
            _settingsScript = value;
            if (Engine.IsEditorHint())
            {
                UpdateSettingsTypeName();
                NotifyPropertyListChanged();
            }
        }
    }

    [Export(PropertyHint.Enum)]
    private string _propertyName;

    // Finding a script's type needs its source code, which exported games may not include, so the name is saved from the editor
    [Export]
    private string _settingsTypeName;

    #endregion

    #region Godot Overrides

    /// <inheritdoc/>
    public override void _ValidateProperty(Dictionary property)
    {
        var name = property["name"].AsStringName();
        if (name == nameof(_settingsTypeName) || (name == nameof(_propertyName) && _settingsScript is null))
        {
            property["usage"] = (int)PropertyUsageFlags.NoEditor;
        }
        else if (name == nameof(_propertyName))
        {
            var settingProperties = _settingsScript.GetScriptType()?
                .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(settingProperty => settingProperty.GetSetMethod() is not null)
                .Select(settingProperty => settingProperty.Name) ?? [];
            property["hint_string"] = string.Join(",", settingProperties);
        }
    }

    #endregion

    #region SettingsComponentDescriptor Overrides

    /// <inheritdoc/>
    public override bool CanHandleSetting(ISettingHandle settingHandle)
    {
        if (GetSettingType(settingHandle.Setting.GetType()) != _componentSettingType)
        {
            return false;
        }
        if (string.IsNullOrWhiteSpace(_settingsTypeName))
        {
            return true;
        }

        return settingHandle.Property.DeclaringType?.FullName == _settingsTypeName
            && (string.IsNullOrWhiteSpace(_propertyName) || settingHandle.Property.Name == _propertyName);
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Gets the type for a custom setting. Override this to use the descriptor for setting classes that aren't part of the library.
    /// </summary>
    /// <param name="settingType">The setting's class.</param>
    /// <returns>The type to treat the setting as, or null if the descriptor can't be used for it.</returns>
    protected virtual SettingType? GetExtendedTypeSettingType(Type settingType)
        => null;

    private void UpdateSettingsTypeName()
    {
        if (_settingsScript is null)
        {
            _settingsTypeName = null;
            return;
        }

        // The type can't be found until the project is built, so a name that was already saved is kept until then
        _settingsTypeName = _settingsScript.GetScriptType()?.FullName ?? _settingsTypeName;
    }

    private SettingType? GetSettingType(Type settingType)
        => settingType switch
        {
            var type when type == typeof(BooleanSetting) => SettingType.Boolean,
            var type when type == typeof(StringSetting) => SettingType.String,
            var type when MatchesGeneric(typeof(NumericSetting<>), type) => SettingType.Numeric,
            var type when MatchesGeneric(typeof(SingleChoiceSetting<>), type) => SettingType.SingleChoice,
            _ => GetExtendedTypeSettingType(settingType)
        };

    private bool MatchesGeneric(Type genericType, Type settingType)
        => settingType.IsGenericType && settingType.GetGenericTypeDefinition() == genericType;

    #endregion
}
