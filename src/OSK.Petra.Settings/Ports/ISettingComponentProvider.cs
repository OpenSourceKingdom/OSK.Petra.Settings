using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Creates the UI components that show settings to the player.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Implemented by an engine integration or the game. It's only needed to use <see cref="ISettingsWorkspace{TSettings}.GetSettingsContainer"/>.</item>
/// </list>
/// </remarks>
public interface ISettingComponentProvider
{
    /// <summary>
    /// Creates a component for a setting.
    /// </summary>
    /// <param name="settingHandle">The setting to show.</param>
    /// <returns>The component, or null to leave the setting out of the UI.</returns>
    ISettingComponent? GetComponent(ISettingHandle settingHandle);
}
