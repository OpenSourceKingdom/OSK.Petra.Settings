using System;
using System.Collections.Generic;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingsContext<TSettings>(Type settingsType, string name, IEnumerable<InvokerContext> contexts) : SettingsContext(settingsType, name, contexts), ISettingsGroupContext<TSettings>
{
    #region ISettingsGroupContext

    public TSettings GetSettings()
        => (TSettings)GetEffectiveSettings();

    #endregion
}
