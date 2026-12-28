namespace OSK.Petra.Settings.Models;

/// <summary>
/// One of the choices of a <see cref="SingleChoiceSetting{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public class SettingChoice<TValue>
{
    /// <summary>
    /// The choice's display name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Explains the choice to the player.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The value the setting gets when this is chosen.
    /// </summary>
    public TValue Value { get; set; } = default!;
}
