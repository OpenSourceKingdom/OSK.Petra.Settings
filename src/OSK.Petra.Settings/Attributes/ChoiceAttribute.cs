using System;

namespace OSK.Petra.Settings.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class ChoiceAttribute<TValue>: Attribute
{
    #region Variables

    public string? Name { get; set; }

    public TValue Value { get; set; } = default!;

    public string? Description { get; set; }

    public bool IsDefault { get; set; }

    #endregion
}
