namespace OSK.Petra.Settings.Events;

/// <summary>
/// Raised after settings were saved and applied to the game.
/// </summary>
/// <typeparam name="TSettings">The settings class.</typeparam>
/// <param name="settings">The settings that were applied.</param>
public class SettingsAppliedEvent<TSettings>(TSettings settings): SettingWorkspaceEvent
{
    /// <summary>
    /// The settings that were applied.
    /// </summary>
    public TSettings Settings => settings;
}
