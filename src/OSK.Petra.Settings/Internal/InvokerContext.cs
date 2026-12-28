using OSK.Expressions.Invoker.Ports;
using System;

namespace OSK.Petra.Settings.Internal;

internal abstract class InvokerContext(Type settingType, string propertyName, IInvoker invoker)
{
    public string PropertyName => propertyName;

    public Type SettingType => settingType;

    public IInvoker Invoker => invoker;
}
