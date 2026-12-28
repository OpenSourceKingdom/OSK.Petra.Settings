using OSK.Expressions.Invoker.Ports;
using System;
using System.Reflection;
using OSK.Petra.Settings.Internal.Services;

namespace OSK.Petra.Settings.Internal;

internal class SettingsGroupInvokerContext(Type settingType, PropertyInfo property, IInvoker invoker, SettingsContext settingsGroup)
    : InvokerContext(settingType, property, invoker)
{
    public SettingsContext SettingsGroup => settingsGroup;
}
