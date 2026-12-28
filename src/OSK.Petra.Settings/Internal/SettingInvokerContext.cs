using OSK.Expressions.Invoker.Ports;
using System;
using System.Reflection;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal;

internal class SettingInvokerContext(Type settingType, PropertyInfo property, IInvoker invoker, ISetting setting)
    : InvokerContext(settingType, property, invoker)
{
    public ISetting Setting => setting;
}
