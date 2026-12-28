using System;

namespace OSK.Petra.Settings;

public static class TypeExtensions
{
    public static bool IsNumericType(this Type type)
    {
        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
        return (underlyingType.IsPrimitive && underlyingType != typeof(bool) && underlyingType != typeof(char)) || underlyingType == typeof(decimal);
    } 
}
