namespace OSK.Petra.Settings.Models;

/// <summary>
/// Holds the current values of a settings class.
/// </summary>
/// <typeparam name="TSettings">The settings class.</typeparam>
public interface ISettingsGroupContext<TSettings>: ISettingsContext
{
    /// <summary>
    /// Creates a settings object from the current values.
    /// </summary>
    TSettings GetSettings();
}
