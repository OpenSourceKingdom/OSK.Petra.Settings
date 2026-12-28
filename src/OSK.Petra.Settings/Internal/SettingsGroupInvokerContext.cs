using OSK.Expressions.Invoker.Ports;
using System;
using OSK.Petra.Settings.Internal.Services;

namespace OSK.Petra.Settings.Internal;

internal class SettingsGroupInvokerContext(Type settingType, string propertyName, IInvoker invoker, SettingsContext settingsGroup)
    : InvokerContext(settingType, propertyName, invoker)
{
    public SettingsContext SettingsGroup => settingsGroup;
}
