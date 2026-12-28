using System;

namespace OSK.Petra.Settings;

/// <summary>
/// Extensions for checking the types of setting properties.
/// </summary>
public static class TypeExtensions
{
    /// <summary>
    /// Checks whether a type is a number, or a nullable number. Characters and booleans are not numbers.
    /// </summary>
    public static bool IsNumericType(this Type type)
    {
        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
        return (underlyingType.IsPrimitive && underlyingType != typeof(bool) && underlyingType != typeof(char)) || underlyingType == typeof(decimal);
    } 
}
