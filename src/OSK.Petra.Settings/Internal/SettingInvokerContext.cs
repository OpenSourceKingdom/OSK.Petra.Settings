using OSK.Expressions.Invoker.Ports;
using System;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal;

internal class SettingInvokerContext(Type settingType, string propertyName, IInvoker invoker, ISetting setting)
    : InvokerContext(settingType, propertyName, invoker)
{
    public ISetting Setting => setting;
}
