using System;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Adds a choice to a property with a <see cref="SingleChoiceSettingAttribute{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">The type of the property.</typeparam>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class ChoiceAttribute<TValue>: Attribute
{
    #region Variables

    /// <summary>
    /// The choice's display name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The value the setting gets when this is chosen.
    /// </summary>
    public TValue Value { get; set; } = default!;

    /// <summary>
    /// Explains the choice to the player.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Whether the choice is the setting's default. If several are, the first one is used.
    /// </summary>
    public bool IsDefault { get; set; }

    #endregion
}
