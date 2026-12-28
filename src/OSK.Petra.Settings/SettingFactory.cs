using System;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings;

/// <summary>
/// A base class for setting factories, which works out the setting's name, description and category.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>When you know the attribute or value type, use <see cref="SettingFactory{TAttribute}"/> or <see cref="SettingFactory{TAttribute, TValue}"/> instead.</item>
/// <item>Factories are created with their constructor's dependencies taken from the service collection.</item>
/// </list>
/// </remarks>
public abstract class SettingFactory : ISettingFactory
{
    #region ISettingFactory

    /// <inheritdoc/>
    public ISetting BuildSetting(PropertyInfo propertyInfo, object? initialValue, GameSettingAttribute? settingAttribute = null)
    {
        if (propertyInfo is null)
        {
            throw new ArgumentNullException(nameof(propertyInfo));
        }

        return BuildSetting(propertyInfo, settingAttribute?.Name ?? SettingNameFormatter.FormatName(propertyInfo.Name),
            settingAttribute?.Description, settingAttribute?.Category, initialValue, settingAttribute);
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
    /// <param name="initialValue">The value the property has on a new settings object.</param>
    /// <param name="settingAttribute">The property's setting attribute, if it has one.</param>
    protected abstract ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, GameSettingAttribute? settingAttribute);

    #endregion
}
