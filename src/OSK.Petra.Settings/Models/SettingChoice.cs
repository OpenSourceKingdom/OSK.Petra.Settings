namespace OSK.Petra.Settings.Models;

/// <summary>
/// One of the choices of a <see cref="SingleChoiceSetting{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public class SettingChoice<TValue> : ISettingChoice
{
    #region ISettingChoice

    /// <summary>
    /// The choice's display name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Explains the choice to the player.
    /// </summary>
    public string? Description { get; set; }

    /// <inheritdoc/>
    public object? GetRawValue()
        => Value;

    #endregion

    /// <summary>
    /// The value the setting gets when this is chosen.
    /// </summary>
    public TValue Value { get; set; } = default!;

    /// <summary>
    /// Whether the choice is the setting's default when it comes from a <see cref="Ports.ISettingChoiceProvider{TValue}"/>. If several are, the first one is used.
    /// </summary>
    public bool IsDefault { get; set; }
}
