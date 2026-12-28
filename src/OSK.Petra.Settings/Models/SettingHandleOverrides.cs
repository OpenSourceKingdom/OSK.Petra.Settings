namespace OSK.Petra.Settings.Models;

/// <summary>
/// Changes how a setting is shown, without changing the setting itself.
/// </summary>
public class SettingHandleOverrides
{
    /// <summary>
    /// The name to show, or null for the setting's own.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description to show, or null for the setting's own.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The category to show, or null for the setting's own.
    /// </summary>
    public string? Category { get; set; }
}
