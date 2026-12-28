using OSK.Petra.Settings.Internal;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
using System;

namespace OSK.Petra.Settings;

/// <summary>
/// Creates settings contexts without dependency injection or storage.
/// </summary>
public static class GameSettings
{
    #region Api

    /// <summary>
    /// Creates a context for a settings class, starting from its default values or from the given settings.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Nothing is loaded or saved. To store settings, use <see cref="Ports.ISettingsService"/>.</item>
    /// <item>For values that may be invalid, such as ones from a file, create the context without settings and check the output of <see cref="ISettingsContext.ApplySettings"/>.</item>
    /// <item>Choice providers need a public parameterless constructor here, because there's nothing to get their dependencies from.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TSettings">The settings class. It needs a public parameterless constructor.</typeparam>
    /// <param name="settings">The values to start from, or null to start from the defaults.</param>
    /// <returns>The context for the settings.</returns>
    /// <exception cref="ArgumentException">One or more of the values in <paramref name="settings"/> are invalid.</exception>
    /// <exception cref="InvalidOperationException">The class has a property with a type that isn't supported.</exception>
    public static ISettingsGroupContext<TSettings> CreateSettingsContext<TSettings>(TSettings? settings = null)
        where TSettings : class
    {
        var settingsService = new SettingsService([], EmptyServiceProvider.Instance);
        var context = settingsService.CreateSettingsContext<TSettings>();

        if (settings is null)
        {
            return context;
        }

        var applyOutput = context.ApplySettings(settings);
        if (!applyOutput.IsSuccessful)
        {
            throw new ArgumentException(applyOutput.GetErrorString(), nameof(settings));
        }

        return context;
    }

    #endregion
}
