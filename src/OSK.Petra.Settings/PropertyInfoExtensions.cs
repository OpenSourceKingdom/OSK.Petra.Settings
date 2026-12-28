using System;
using System.Reflection;

namespace OSK.Petra.Settings;

/// <summary>
/// Extensions for reading setting properties.
/// </summary>
public static class PropertyInfoExtensions
{
    /// <summary>
    /// Gets the type of a property, without the nullable wrapper when it has one.
    /// </summary>
    public static Type GetPropertyType(this PropertyInfo propertyInfo)
        => Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;
}
