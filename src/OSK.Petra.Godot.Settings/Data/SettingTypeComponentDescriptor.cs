using Godot;
using Godot.Collections;
using OSK.Extensions.Petra.Godot.Roslyn;
using System;
using System.Linq;
using System.Reflection;
using OSK.Petra.Settings;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Godot.Settings.Data;

[GlobalClass]
public partial class SettingTypeComponentDescriptor : SettingsComponentDescriptor
{
    #region Variables

    [Export]
    private SettingType _componentSettingType;

    [Export]
    private CSharpScript _settingsScript;

    [Export]
    private string _propertyName;

    #endregion

    #region Godot Overrides


    public override Array<Dictionary> _GetPropertyList()
    {
        var list = new Array<Dictionary>
        {
            // Settings type dropdown
            new Dictionary
            {
                { "name", "_settingsScript" },
                { "type", (int)Variant.Type.Object },
                { "hint", (int)PropertyHint.ResourceType },
                { "hint_string", "Script" }
            }
        };

        // Only show property dropdown if script selected
        if (_settingsScript != null)
        {
            list.Add(new Dictionary
            {
                { "name", "_propertyName" },
                { "type", (int)Variant.Type.String },
                { "hint", (int)PropertyHint.Enum },
                { "hint_string", 
                    string.Join(", ", _settingsScript.GetScriptType().GetProperties().Select(p =>
                    {
                        var settingAttribute = p.GetCustomAttribute<GameSettingAttribute>();
                        return settingAttribute?.Name ?? p.Name;
                    })) 
                }
            });
        }

        return list;
    }

    #endregion

    #region SettingsComponentDescriptor Overrides

    public override bool CanHandleSetting(ISettingHandle settingHandle)
    {
        var settingType = settingHandle.Setting.GetType();
        var actualSettingType = GetSettingType(settingType);

        if (actualSettingType is SettingType.Numeric)
        {
            var underlyingNumericType = settingType.GetGenericArguments()[0];
            return underlyingNumericType.IsNumericType() && _componentSettingType is SettingType.Numeric;
        }


        return actualSettingType == _componentSettingType;
    }

    #endregion

    #region Helpers

    protected virtual SettingType GetExtendedTypeSettingType(Type settingType)
        => throw new NotImplementedException("The default setting type descriptor only supports boolean, string, numeric, and single choice settings. Please extend if custom setting types are used.");

    private SettingType GetSettingType(Type settingType)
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
