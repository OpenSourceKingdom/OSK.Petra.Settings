using System.Collections.Generic;

namespace OSK.Petra.Settings.Models;

public interface ISettingsContainer
{
    public string Name { get; }

    public IReadOnlyCollection<ISettingComponent> Components { get; }

    public IReadOnlyCollection<ISettingsContainer> SubContainers { get; }
}
