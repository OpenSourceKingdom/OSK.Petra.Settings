using System;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

/// <summary>
/// A base class for setting factories that read a specific attribute and build settings for a specific type of value.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The default value is the attribute's <see cref="GameSettingAttribute{TValue}.Default"/> when it's set, otherwise the property's initial value.</item>
/// </list>
/// </remarks>
/// <typeparam name="TAttribute">The attribute with the setting's options.</typeparam>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public abstract class SettingFactory<TAttribute, TValue>: SettingFactory<TAttribute>
    where TAttribute: GameSettingAttribute<TValue>
{
    #region SettingFactory Overrides

    /// <inheritdoc/>
    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, GameSettingAttribute? settingAttribute)
        // Read here because the default can also be on a plain GameSettingAttribute, which isn't a TAttribute
        => base.BuildSetting(propertyInfo, name, description, category,
            settingAttribute is GameSettingAttribute<TValue> { HasDefault: true } defaultAttribute ? defaultAttribute.Default : initialValue, settingAttribute);

    /// <inheritdoc/>
    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, TAttribute? settingAttribute)
    {
        var expectedPropertyType = typeof(TValue);
        if (!expectedPropertyType.IsAssignableFrom(propertyInfo.PropertyType))
        {
            throw new InvalidOperationException($"Setting Factory <-> Setting Type Mismatch. Setting Factory '{GetType().FullName}' expects properties of type '{expectedPropertyType.FullName}' but the provided setting '{name}' was of type '{propertyInfo.PropertyType.FullName}'");
        }

        return BuildSetting(propertyInfo, name, description, category, (TValue?)initialValue, settingAttribute);
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Builds the setting for a property.
    /// </summary>
    /// <param name="propertyInfo">The property the setting is for.</param>
    /// <param name="name">The setting's display name, from the attribute or the property's name.</param>
    /// <param name="description">The setting's description, if it has one.</param>
    /// <param name="category">The setting's category, if it has one.</param>
    /// <param name="defaultValue">The setting's default value.</param>
    /// <param name="settingAttribute">The property's attribute, or null if it has none or one of another type.</param>
    protected abstract ISetting<TValue> BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, TValue? defaultValue, TAttribute? settingAttribute);

    #endregion
}
