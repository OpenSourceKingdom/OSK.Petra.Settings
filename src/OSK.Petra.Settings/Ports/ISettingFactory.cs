using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Builds the settings for properties of a certain type.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Register one with a <see cref="SettingFactoryDescriptor"/>.</item>
/// <item><see cref="SettingFactory{TAttribute, TValue}"/> is the easiest way to implement this.</item>
/// </list>
/// </remarks>
public interface ISettingFactory
{
    /// <summary>
    /// Builds the setting for a property.
    /// </summary>
    /// <param name="propertyInfo">The property the setting is for.</param>
    /// <param name="initialValue">The value the property has on a new settings object.</param>
    /// <param name="settingAttribute">The property's setting attribute, if it has one.</param>
    ISetting BuildSetting(PropertyInfo propertyInfo, object? initialValue, GameSettingAttribute? settingAttribute = null);
}
