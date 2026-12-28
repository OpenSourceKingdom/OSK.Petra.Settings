using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

/// <summary>
/// A base class for setting factories that read a specific attribute.
/// </summary>
/// <typeparam name="TAttribute">The attribute with the setting's options.</typeparam>
public abstract class SettingFactory<TAttribute>: SettingFactory
    where TAttribute: GameSettingAttribute
{
    #region SettingFactory Overrides

    /// <inheritdoc/>
    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, GameSettingAttribute? settingAttribute)
        => BuildSetting(propertyInfo, name, description, category, initialValue, settingAttribute as TAttribute);

    #endregion

    #region Helpers

    /// <summary>
    /// Builds the setting for a property.
    /// </summary>
    /// <param name="propertyInfo">The property the setting is for.</param>
    /// <param name="name">The setting's display name, from the attribute or the property's name.</param>
    /// <param name="description">The setting's description, if it has one.</param>
    /// <param name="category">The setting's category, if it has one.</param>
    /// <param name="initialValue">The value the property has on a new settings object.</param>
    /// <param name="settingAttribute">The property's attribute, or null if it has none or one of another type.</param>
    protected abstract ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, TAttribute? settingAttribute);

    #endregion
}
