using System;

namespace OSK.Petra.Settings.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, AllowMultiple = false)]
public class SettingGroupAttribute: Attribute
{
    public string? Name { get; set; }
}
