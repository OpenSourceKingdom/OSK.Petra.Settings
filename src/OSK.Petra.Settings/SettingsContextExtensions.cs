using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

/// <summary>
/// Extensions for <see cref="ISettingsContext"/>.
/// </summary>
public static class SettingsContextExtensions
{
    /// <summary>
    /// Creates a settings object from the context's current values.
    /// </summary>
    /// <typeparam name="TSettings">The settings class the context was created for.</typeparam>
    /// <exception cref="System.InvalidCastException">The context was created for a different settings class.</exception>
    public static TSettings GetEffectiveSettings<TSettings>(this ISettingsContext context)
        => (TSettings)context.GetEffectiveSettings();
}
