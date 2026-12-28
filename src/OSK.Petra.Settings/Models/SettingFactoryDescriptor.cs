using System;
using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.Models;

public class SettingFactoryDescriptor(Type factoryType, Func<Type, GameSettingAttribute?, bool> typeValidationFunction)
{
    public Type FactoryType => factoryType;

    public bool CanHandleProperty(Type propertyType, GameSettingAttribute? gameSettingAttribute)
        => typeValidationFunction(propertyType, gameSettingAttribute);
}