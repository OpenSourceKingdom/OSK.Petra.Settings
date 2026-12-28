using System;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Names a group of settings, which is a settings class or a property that holds one.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A name on the property is used over a name on the class.</item>
/// </list>
/// </remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, AllowMultiple = false)]
public class SettingGroupAttribute: Attribute
{
    /// <summary>
    /// The group's display name. When it isn't set, it's created from the property's name, or the class's name for the top group.
    /// </summary>
    public string? Name { get; set; }
}
