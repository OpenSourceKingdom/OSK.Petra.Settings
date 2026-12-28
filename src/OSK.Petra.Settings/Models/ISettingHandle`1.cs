namespace OSK.Petra.Settings.Models;

/// <summary>
/// Holds the current value of a setting with a specific type of value.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public interface ISettingHandle<TValue>: ISettingHandle
{
    /// <summary>
    /// The current value.
    /// </summary>
    TValue? CurrentValue { get; }
}
