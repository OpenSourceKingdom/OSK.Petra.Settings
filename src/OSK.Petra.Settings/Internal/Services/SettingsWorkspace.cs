using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingsWorkspace<TSettings>(ISettingsGroupContext<TSettings> settingsContext, IReadOnlyCollection<string> loadErrors,
    ISettingsAdapter<TSettings> settingsAdapter, ISettingComponentProvider? componentProvider,
    SettingsProvider<TSettings>? settingsProvider) : ISettingsWorkspace<TSettings>
    where TSettings : class
{
    #region Variables

    private TSettings _currentSettings = settingsContext.GetSettings();

    #endregion

    #region ISettingsWorkspace

    public event Action<SettingWorkspaceEvent>? OnEvent;

    public ISettingsGroupContext<TSettings> Context => settingsContext;

    public IReadOnlyCollection<string> LoadErrors => loadErrors;

    public ISettingsContainer GetSettingsContainer()
        => componentProvider is null
            ? throw new InvalidOperationException($"Setting components can not be created because no {nameof(ISettingComponentProvider)} was registered.")
            : CreateSettingsContainer(settingsContext, componentProvider);

    public TSettings GetCurrentSettings()
        => _currentSettings;

    public void UndoSettingChanges()
    {
        settingsContext.ApplySettings(_currentSettings);
    }

    public async Task<Output<TSettings>> ApplySettingsAsync(CancellationToken cancellationToken = default)
    {
        var settings = settingsContext.GetSettings();
        var saveOutput = await settingsAdapter.SaveAsync(settings, cancellationToken);
        if (saveOutput.IsSuccessful)
        {
            _currentSettings = settings;
            settingsProvider?.SetCurrent(settings);
            settingsAdapter.Apply(settings);
            OnEvent?.Invoke(new SettingsAppliedEvent<TSettings>(settings));
        }

        return saveOutput;
    }

    public Task<Output<TSettings>> ApplyDefaultSettingsAsync(CancellationToken cancellationToken = default)
    {
        settingsContext.ApplyDefaults();
        return ApplySettingsAsync(cancellationToken);
    }

    #endregion

    #region Helpers

    private static SettingsContainer CreateSettingsContainer(ISettingsContext context, ISettingComponentProvider componentProvider)
        => new()
        {
            Name = context.Name,
            SettingsContext = context,
            Components = [.. context.Settings.Select(componentProvider.GetComponent).OfType<ISettingComponent>()],
            SubContainers = [.. context.SubGroups.Select(subGroup => CreateSettingsContainer(subGroup, componentProvider))]
        };

    #endregion
}
