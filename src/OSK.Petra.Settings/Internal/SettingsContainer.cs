using System.Collections.Generic;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal;

internal class SettingsContainer: ISettingsContainer
{
    public required string Name { get; set; }

    public required ISettingsContext SettingsContext { get; set; }

    public required IReadOnlyCollection<ISettingComponent> Components { get; set; }

    public required IReadOnlyCollection<ISettingsContainer> SubContainers { get; set; }
}
