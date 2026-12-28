using System;
using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// Registers a factory for a type of setting property.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Add these to the service collection as singletons. They're checked before the built-in factories, in the order they were registered.</item>
/// <item>A class or struct is normally a group of settings. With a factory that can handle it, it's a single setting instead.</item>
/// </list>
/// </remarks>
/// <param name="factoryType">The <see cref="Ports.ISettingFactory"/> to use. An open generic type, such as <c>typeof(MyFactory&lt;&gt;)</c>, is created with the property's type.</param>
/// <param name="typeValidationFunction">Checks if the factory should be used, from the property's type and its setting attribute.</param>
public class SettingFactoryDescriptor(Type factoryType, Func<Type, GameSettingAttribute?, bool> typeValidationFunction)
{
    /// <summary>
    /// The factory to use.
    /// </summary>
    public Type FactoryType => factoryType;

    /// <summary>
    /// Checks whether the factory should be used for a property.
    /// </summary>
    /// <param name="propertyType">The property's type.</param>
    /// <param name="gameSettingAttribute">The property's setting attribute, if it has one.</param>
    public bool CanHandleProperty(Type propertyType, GameSettingAttribute? gameSettingAttribute)
        => typeValidationFunction(propertyType, gameSettingAttribute);
}
