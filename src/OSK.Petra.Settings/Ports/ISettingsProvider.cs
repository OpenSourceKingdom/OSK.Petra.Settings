namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Gives access to the current settings, for code that uses them but doesn't change them.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>To change settings, open a workspace with <see cref="ISettingsService"/>. A workspace has its own <see cref="Models.ISettingsWorkspace{TSettings}.GetCurrentSettings"/>.</item>
/// </list>
/// </remarks>
/// <typeparam name="TSettings">The settings class.</typeparam>
public interface ISettingsProvider<TSettings>
    where TSettings : class
{
    /// <summary>
    /// Gets the settings that were last loaded or applied by any workspace, or the defaults if that hasn't happened yet.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This doesn't load the settings. Open a workspace when the game starts, so the saved settings are used.</item>
    /// <item>Call this each time the settings are needed, because an object from an earlier call isn't updated.</item>
    /// <item>Don't change the returned object, because it's shared.</item>
    /// </list>
    /// </remarks>
    TSettings GetCurrent();
}
