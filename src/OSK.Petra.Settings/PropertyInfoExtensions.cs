using System;
using System.Reflection;

namespace OSK.Petra.Settings;

public static class PropertyInfoExtensions
{
    public static Type GetPropertyType(this PropertyInfo propertyInfo)
        => Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;
}
