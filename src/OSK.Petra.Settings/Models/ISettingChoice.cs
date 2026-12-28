namespace OSK.Petra.Settings.Models;

/// <summary>
/// One of the choices of an <see cref="ISingleChoiceSetting"/>, for code that doesn't know the type of the value.
/// </summary>
public interface ISettingChoice
{
    /// <summary>
    /// The choice's display name.
    /// </summary>
    string? Name { get; }

    /// <summary>
    /// Explains the choice to the player.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// Gets the value the setting gets when this is chosen.
    /// </summary>
    object? GetRawValue();
}
