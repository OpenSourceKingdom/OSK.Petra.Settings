using System;
using OSK.Petra.Settings.Events;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A UI component that shows a setting and lets the player change it.
/// </summary>
public interface ISettingComponent
{
    /// <summary>
    /// Raised when the player changes the setting with this component.
    /// </summary>
    event Action<SettingChangedEvent>? OnSettingsChanged;
}
