using OSK.Operations.Outputs.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingsWorkspace<TSettings>(SettingsContext settingsContext, ISettingComponentProvider componentProvider, ISettingsRepository<TSettings> settingsRepository) : ISettingsWorkspace<TSettings>
{
    #region Variables

    private TSettings _currentSettings = (TSettings)settingsContext.GetEffectiveSettings();

    #endregion

    #region ISettingsWorkspace

    public event Action<SettingWorkspaceEvent>? OnEvent;

    public ISettingsContainer GetSettingsContainer()
        => CreateSettingsContainer(settingsContext);

    public TSettings GetCurrentSettings()
        => _currentSettings;

    public void UndoSettingChanges()
    {
        settingsContext.ApplySettings(_currentSettings);
    }

    public Task<Output<TSettings>> ApplySettingsAsync(CancellationToken cancellationToken = default)
    {
        _currentSettings = (TSettings)settingsContext.GetEffectiveSettings();
        return settingsRepository.SaveAsync(_currentSettings, cancellationToken);
    }

    public Task<Output<TSettings>> ApplyDefaultSettingsAsync(CancellationToken cancellationToken = default)
    {
        settingsContext.ApplyDefaults();
        _currentSettings = (TSettings)settingsContext.GetEffectiveSettings();
        return settingsRepository.SaveAsync(_currentSettings, cancellationToken);
    }

    #endregion

    #region Helpers

    private SettingsContainer CreateSettingsContainer(ISettingsContext context)
        => new()
        {
            Name = context.Name,
            SettingsContext = context,
            Components = [.. context.Settings.Select(componentProvider.GetComponent).OfType<ISettingComponent>()],
            SubContainers = [.. context.SubGroups.Select(CreateSettingsContainer)]
        };

    #endregion
}