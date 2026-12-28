namespace OSK.Petra.Settings.Events;

/// <summary>
/// Raised when the player sets a value with a component.
/// </summary>
/// <param name="value">The new value.</param>
public class SettingValueChangedEvent(object? value): SettingChangedEvent
{
    /// <summary>
    /// The new value.
    /// </summary>
    public object? NewValue => value;
}
