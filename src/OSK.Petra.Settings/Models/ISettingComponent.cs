using System;
using OSK.Petra.Settings.Events;

namespace OSK.Petra.Settings.Models;

public interface ISettingComponent
{
    event Action<SettingChangedEvent>? OnSettingsChanged;
}
