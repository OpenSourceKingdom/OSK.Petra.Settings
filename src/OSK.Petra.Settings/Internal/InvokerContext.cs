using OSK.Expressions.Invoker.Ports;
using System;
using System.Reflection;

namespace OSK.Petra.Settings.Internal;

internal abstract class InvokerContext(Type settingType, PropertyInfo property, IInvoker invoker)
{
    public PropertyInfo Property => property;

    public Type SettingType => settingType;

    public IInvoker Invoker => invoker;
}
