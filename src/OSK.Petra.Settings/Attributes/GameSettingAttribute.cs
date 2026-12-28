using System;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a setting property.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The attribute is optional. Every public property with a setter is a setting.</item>
/// <item>To set a default or validation options, use the attribute for the property's type, such as <see cref="NumericSettingAttribute{TNumeric}"/>.</item>
/// </list>
/// </remarks>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class GameSettingAttribute: Attribute
{
    #region Api

    /// <summary>
    /// The display name. When it isn't set, it's created from the property's name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Explains the setting to the player.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// A category to organize settings by.
    /// </summary>
    public string? Category { get; set; }

    #endregion
}
