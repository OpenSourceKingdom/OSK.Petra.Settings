using System;

namespace OSK.Petra.Settings.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class GameSettingAttribute: Attribute
{
    #region Api

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    #endregion
}
