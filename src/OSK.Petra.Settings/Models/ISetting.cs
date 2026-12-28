namespace OSK.Petra.Settings.Models;

/// <summary>
/// Describes a setting: what it's called and its default. The current value is on its <see cref="ISettingHandle"/>.
/// </summary>
public interface ISetting
{
    /// <summary>
    /// The display name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Explains the setting to the player.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// A category to organize settings by.
    /// </summary>
    string? Category { get; }

    /// <summary>
    /// Gets the default value.
    /// </summary>
    object? GetDefaultValue();
}
