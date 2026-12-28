using OSK.Operations.Outputs.Models;
using System;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Events;

namespace OSK.Petra.Settings.Models;

public interface ISettingsWorkspace<TSettings>
{
    event Action<SettingWorkspaceEvent>? OnEvent;

    ISettingsContainer GetSettingsContainer();

    TSettings GetCurrentSettings();

    void UndoSettingChanges();

    Task<Output<TSettings>> ApplyDefaultSettingsAsync(CancellationToken cancellationToken = default);

    Task<Output<TSettings>> ApplySettingsAsync(CancellationToken cancellationToken = default);
}
