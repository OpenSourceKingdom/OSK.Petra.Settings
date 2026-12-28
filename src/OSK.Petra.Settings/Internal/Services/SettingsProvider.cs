using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingsProvider<TSettings>(IEnumerable<SettingFactoryDescriptor> customFactoryDescriptors, IServiceProvider serviceProvider) : ISettingsProvider<TSettings>
    where TSettings : class
{
    #region Variables

    private TSettings? _currentSettings;
    private TSettings? _defaultSettings;

    #endregion

    #region ISettingsProvider

    public TSettings GetCurrent()
        => _currentSettings ?? (_defaultSettings ??= new SettingsService(customFactoryDescriptors, serviceProvider).CreateSettingsContext<TSettings>().GetSettings());

    #endregion

    #region Api

    public void SetCurrent(TSettings settings)
        => _currentSettings = settings;

    #endregion
}
