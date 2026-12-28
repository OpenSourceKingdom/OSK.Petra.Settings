using System.Collections.Generic;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// The UI components for a group of settings.
/// </summary>
public interface ISettingsContainer
{
    /// <summary>
    /// The group's display name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The components for the settings directly in this group.
    /// </summary>
    public IReadOnlyCollection<ISettingComponent> Components { get; }

    /// <summary>
    /// The containers for the groups inside this group.
    /// </summary>
    public IReadOnlyCollection<ISettingsContainer> SubContainers { get; }
}
